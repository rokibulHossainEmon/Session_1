using Microsoft.AspNetCore.Mvc;
using Session_1.Models;

namespace Session_1.Controllers
{
    public class ShoppingController : Controller
    {
        private ShopDbContext db;
        public ShoppingController(ShopDbContext db)
        {
            this.db = db;
        }
        public IActionResult Index()
        {
            ViewBag.msg = TempData["msg"];
            return View(db.Products.ToList());
        }
        public IActionResult SignUp()
        {
            return View();
        }
        public IActionResult AddToCard(int pid, double qty)
        {
            bool itemFound= false;
            string msg = "";

            if (pid > 0 && qty >0)
            {
                var prod = db.Products.FirstOrDefault(x=>x.Id==pid);
                
                if (prod != null)
                {
                    List<Product> items = new List<Product>();
                    var xItems = HttpContext.Session.GetObject<List<Product>>("cart");
                    if (xItems != null)
                    {
                         foreach(var item in xItems)
                        {
                            if(pid==item.Id)
                            {
                                item.Quantity += qty;
                                itemFound = true;
                                msg = "Item already added, new quantity is added!!";
                            }
                            items.Add(item);
                        }
                         if(!itemFound)
                        {
                            prod.Quantity=qty;
                            items.Add(prod);
                            msg = "New item is added with existing items!!!";

                        }
                        HttpContext.Session.Setobject<List<Product>>("cart", items);
                    }
                    else
                    {
                        prod.Quantity = qty;
                        items.Add(prod);
                        HttpContext.Session.Setobject<List<Product>>("cart",items);
                        msg = "new items is added to empty card";
                    }

                }
                else
                {
                    msg = "Item not found";
                }
            }
            else
            {
                msg = "Item id or qty could not be Zerro!!";
            }
            TempData["msg"] = msg;
            return RedirectToAction(nameof(Index));
          
        }

        public IActionResult ShowCard(int pid , double qty)
        {
            List<Product> items = HttpContext.Session.GetObject<List<Product>>("cart");
            if(items!=null && items.Count != 0)
            {
                return View(items.ToList());
            }
            else
            {
                items=new List<Product>();
                return View();
            }
        }
        public IActionResult RemoveFromCart(int? id)
        {
            if(id==null)
            { return NotFound(); }
            List<Product> ProductList = HttpContext.Session.GetObject<List<Product>>("cart");
            var removeItems= ProductList.FirstOrDefault(x => x.Id==id);
            ProductList.Remove(removeItems);
            HttpContext.Session.Setobject("cart",ProductList);
            return RedirectToAction(nameof(ShowCard));
        }

        public IActionResult CheckOut()
        {
            var us = HttpContext.Session.GetString("un");
            var id = HttpContext.Session.GetString("id");
            if(us!=null)
            {
                return RedirectToAction(nameof(CheckOut));
            }
            else
            {
                return View(nameof(Login) );
            }
        }
        public IActionResult ConfirmOrder()
        {
            return View();
        }
        public IActionResult Login(AppUser appUser)
        {
            var userName = db.AppUsers.FirstOrDefault(x => x.UserName == appUser.UserName );
            var password = db.AppUsers.FirstOrDefault(x=>x.Password== appUser.Password);
            if(userName!=null && password!=null)
            {
                HttpContext.Session.SetString("un",appUser.UserName);
                HttpContext.Session.SetString("id", appUser.Password);
                return RedirectToAction(nameof(ConfirmOrder));
            }
            else
            {
                TempData["WrongInfo"] = "Wrong Information";
                return View(appUser);
            }
            
        }
        [HttpPost]
        public async Task <IActionResult> SignUp([Bind("UserName","Password")] AppUser appUser)
        {
            string msg = "";
            if(ModelState.IsValid)
            {
                appUser.Role = 1;
                appUser.IsActive = 1;

                var checkUserName=db.AppUsers.FirstOrDefault(x=>x.UserName.ToLower()==appUser.UserName.ToLower());
                if(checkUserName!=null)
                {
                    TempData["signUp"] = "User name already exist!!";
                }
                db.AppUsers.Add(appUser);
                await db.SaveChangesAsync();
                HttpContext.Session.SetString("un", appUser.UserName);
                HttpContext.Session.SetString("id", appUser.Password);

                appUser.UserName = null;
                appUser.Password = null;
                TempData["signUp"] = "Successfully Create an Account!!";
                return RedirectToAction(nameof(Login));
            }
            else
            {
                msg = "Invalid Username or password!!!";
                return View(appUser);
            }
            return View();
        }
    }
}
