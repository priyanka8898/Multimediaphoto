using Microsoft.AspNetCore.Mvc;
using Multimediaphoto.Models;
using System.IO;

namespace Multimediaphoto.Controllers
{
    public class SampleController : Controller
    {
        ProductDbContext db;
        IWebHostEnvironment env;
        public SampleController(IWebHostEnvironment env)
        {
            this.env = env;
            this.db = new ProductDbContext();
        }
        public IActionResult Index()
        {
            ViewData["tblproducts"] = db.TblProducts.ToList();
            return View();
        }
        [HttpPost]
        public IActionResult Index( TblProduct p, IFormFile[] images)
        {
            string folderpath = env.WebRootPath + "/ProfilePhoto/" + p.ProductName;
            if(!Directory.Exists(folderpath))
            {
                Directory.CreateDirectory(folderpath);
            }
            int i = 1;
            string data = "";
            foreach(IFormFile f in images)
            {
                string imgname = i + Path.GetExtension(f.FileName);
                string imgpath = folderpath + "/" + imgname;
                FileStream fs = new FileStream(imgpath, FileMode.Create);
                f.CopyTo(fs);
                data += "," + imgname;
                i++;
            }
            data = data.Substring(1, data.Length - 1);
            p.ProfilePhoto = data;
            db.TblProducts.Add(p);
            db.SaveChanges();
            ModelState.Clear();
            ViewBag.msg = "Product Added Successfully";
            ViewData["tblproducts"] = db.TblProducts.ToList();
            return View();
        }

    }
}
