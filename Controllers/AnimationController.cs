using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data;
using WebApplication1.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;

namespace WebApplication1.Controllers
{
    public class AnimationController : Controller
    {

        private readonly CmsContext _context;
        public AnimationController(CmsContext context)
        {
            _context = context;
        }
        

       

        public async Task<IActionResult> Index(int pageNumber = 1, int pageSize = 5)
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("UserId")))
            {
                return RedirectToAction("Login");
            }

            var totalItems = await _context.Tabletests1121755.CountAsync();

            var users = await _context.Tabletests1121755
                .OrderBy(u => u.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewData["CurrentPage"] = pageNumber;
            ViewData["TotalPages"] = (int)Math.Ceiling((double)totalItems / pageSize);

            return View(users);
        }





        [HttpGet]
        public IActionResult Login()
        {
            // 建立空白 model 給登入頁面填寫
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _context.Tabletests1121755
                    .FirstOrDefaultAsync(u => u.Id == model.Id && u.Password == model.Password);

                if (user != null)
                {
                    HttpContext.Session.SetString("UserId", user.Id.ToString());
                    return RedirectToAction("Index");
                }

                ModelState.AddModelError("", "帳號或密碼錯誤");
            }

            return View(model);
        }

        //刪除
        [HttpGet]
        public async Task<IActionResult>Delete(int?id)
        {
            if(id== null || _context.Tabletests1121755==null)
            {
                return NotFound();
            }

            var animation = await _context.Tabletests1121755.FirstOrDefaultAsync(u => u.Id == id);

            if (animation == null)
            {
                return NotFound();
            }

            return View(animation);
        }

        [HttpPost,ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult>DeleteConfirmed(int id)
        {
            if(_context.Tabletests1121755==null)
            {
                return Problem("Emtity set 'CmsContext.Animation'is null");
            }
            var animation = await _context.Tabletests1121755.FindAsync(id);

            if (animation != null)
            {
                _context.Tabletests1121755.Remove(animation);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        //建立
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Animation animation)
        {
            if (ModelState.IsValid)
            {
                _context.Add(animation);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(animation);
        }

        // 查詢表單 + 查詢結果都使用 GET
        [HttpGet]
        public async Task<IActionResult> Query(string Name)
        {
            // 如果沒有輸入名稱，回傳空畫面
            if (string.IsNullOrEmpty(Name))
            {
                return View(); // View 沒有 Model → 就不顯示查詢結果
            }

            // 有輸入名稱，執行查詢（模糊比對）
            var users = await _context.Tabletests1121755
                .Where(p => p.Name.Contains(Name)) // 支援模糊查詢
                .OrderBy(p => p.Name)
                .ToListAsync();

            return View(users); // 傳給同一個 Query.cshtml 顯示結果
        }

        //修改
        // GET: Animation/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var animation = await _context.Tabletests1121755.FindAsync(id);
            if (animation == null)
                return NotFound();

            return View(animation);
        }

        // POST: Animation/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Animation animation)
        {
            if (id != animation.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(animation);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Tabletests1121755.Any(e => e.Id == id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }

            return View(animation);
        }



    }




}

