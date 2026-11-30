using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using _31241027237_NguyenThiAnhHang.Data;
using _31241027237_NguyenThiAnhHang.Models;
using _31241027237_NguyenThiAnhHang.Extension;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System.IO;
using System.Text;
using System.Net.Mail;
using System.Net;

namespace _31241027237_NguyenThiAnhHang.Controllers
{
    public class MoviesController : Controller
    {
    private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _config; // Thêm biến này
    private readonly ILogger<MoviesController> _logger;

        // Cập nhật hàm khởi tạo để nhận IConfiguration
    public MoviesController(ApplicationDbContext context, IWebHostEnvironment env, IConfiguration config, ILogger<MoviesController> logger)
        {
            _context = context;
            _env = env;
        _config = config;
        _logger = logger;
        }

        [HttpGet]
        public IActionResult Checkout()
        {
            return View(new ShippingDetail { ReleaseDate = DateTime.Today });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(ShippingDetail shippingDetail)
        {
            if (!ModelState.IsValid)
            {
                return View(shippingDetail);
            }

            var cart = HttpContext.Session.Get<HoaDon>("HoaDon");
            if (cart == null || cart.ChiTietHoaDons.Count == 0)
            {
                ModelState.AddModelError(string.Empty, "Giỏ hàng đang trống. Vui lòng thêm sản phẩm trước khi đặt hàng.");
                return View(shippingDetail);
            }

            var emailAddress = _config["Email:Address"];
            var appPassword = _config["Email:AppPassword"];
            if (string.IsNullOrWhiteSpace(emailAddress) || string.IsNullOrWhiteSpace(appPassword))
            {
                throw new InvalidOperationException("Email:Address and Email:AppPassword must be configured before checkout.");
            }

            var movieIds = cart.ChiTietHoaDons.Select(item => item.MaMovie).Distinct().ToList();
            var movies = await _context.Movies
                .Where(movie => movieIds.Contains(movie.ID))
                .ToDictionaryAsync(movie => movie.ID);

            if (movies.Count != movieIds.Count)
            {
                ModelState.AddModelError(string.Empty, "Một hoặc nhiều phim trong giỏ hàng không còn tồn tại. Vui lòng kiểm tra lại giỏ hàng.");
                return View(shippingDetail);
            }

            var order = new HoaDon
            {
                NgayLap = DateTime.Now,
                TongTien = cart.ChiTietHoaDons.Sum(item => item.SoLuong * movies[item.MaMovie].Price)
            };

            foreach (var cartItem in cart.ChiTietHoaDons)
            {
                var movie = movies[cartItem.MaMovie];
                order.ChiTietHoaDons.Add(new ChiTietHoaDon
                {
                    HoaDonObj = order,
                    MovieObj = movie,
                    SoLuong = cartItem.SoLuong
                });
            }

            _context.HoaDons.Add(order);
            _context.ShippingDetails.Add(shippingDetail);
            await _context.SaveChangesAsync();

            try
            {
                Func<string, string> enc = WebUtility.HtmlEncode;
                var body = new StringBuilder()
                    .AppendLine("<p>A new order has been submitted</p><hr />")
                    .AppendLine("<p>Items:</p><ul>");

                foreach (var item in order.ChiTietHoaDons)
                {
                    var movie = movies[item.MaMovie];
                    var subtotal = movie.Price * item.SoLuong;
                    body.AppendLine($"<li>{item.SoLuong} x {enc(movie.Title)} (subtotal: {subtotal:N0})</li>");
                }

                body.AppendLine("</ul>")
                    .AppendLine($"<p>Total order value: {order.TongTien:N0}</p><hr />")
                    .AppendLine($"<p>Ship to:<br/>{enc(shippingDetail.Name)}<br/>{enc(shippingDetail.Address)}<br/>{enc(shippingDetail.Mobile)}</p>");

                var emailSent = await EmailServiceNew.SendMailGoogleSmtp(
                    emailAddress,
                    shippingDetail.Email,
                    "New order submitted!",
                    body.ToString(),
                    emailAddress,
                    appPassword);

                if (!emailSent)
                {
                    _logger.LogError("Order {OrderId} was saved, but its confirmation email could not be sent.", order.MaHoaDon);
                }
            }
            catch (SmtpException exception)
            {
                _logger.LogError(exception, "Order {OrderId} was saved, but its confirmation email could not be sent.", order.MaHoaDon);
            }

            HttpContext.Session.Remove("HoaDon");

            return RedirectToAction(nameof(CheckoutCompleted));
        }

        [HttpGet]
        public IActionResult CheckoutCompleted()
        {
            return View();
        }
        
        // Hàm thêm phim vào giỏ hàng
        public ActionResult AddToCart(int id)
        {
            // 1. Kiểm tra Id movie tồn tại hay không
            var movie = _context.Movies.Where(x => x.ID == id).FirstOrDefault();
            if (movie == null)
            {
                return RedirectToAction("Index");
            }

            // 2. Lấy HoaDon từ Session
            var hoaDon = HttpContext.Session.Get<HoaDon>("HoaDon");

            // BẮT BUỘC: Nếu giỏ hàng đang trống (lần đầu thêm), phải khởi tạo mới để không bị lỗi null
            if (hoaDon == null)
            {
                hoaDon = new HoaDon();
            }

            // 3. Kiểm tra sản phẩm đã có trong giỏ chưa
            var chiTietHoaDon = hoaDon.ChiTietHoaDons.Where(x => x.MaMovie == id).FirstOrDefault();

            if (chiTietHoaDon == null)
            {
                // Nếu chưa có, tạo mới chi tiết hóa đơn
                chiTietHoaDon = new ChiTietHoaDon();
                chiTietHoaDon.MaMovie = id;
                chiTietHoaDon.MovieObj = movie;
                chiTietHoaDon.SoLuong = 1;
                hoaDon.ChiTietHoaDons.Add(chiTietHoaDon);
            }
            else
            {
                // Nếu có rồi thì tăng số lượng lên 1
                chiTietHoaDon.SoLuong++;
            }

            // 4. Tính lại tổng tiền
            hoaDon.TongTien = hoaDon.ChiTietHoaDons.Sum(x => x.SoLuong * x.MovieObj.Price);

            // 5. Lưu lại vào Session
            HttpContext.Session.Set<HoaDon>("HoaDon", hoaDon);

            // 6. Trả về View hiển thị giỏ hàng (sẽ tạo ở bước 8.7)
            return View(hoaDon);
        }
        public ActionResult RemoveFromCart(int maMovies)
{
    var hoaDon = HttpContext.Session.Get<HoaDon>("HoaDon");
    
    if (hoaDon != null)
    {
        var chiTietHoaDon = hoaDon.ChiTietHoaDons.Where(x => x.MaMovie == maMovies).FirstOrDefault();
        if (chiTietHoaDon != null)
        {
            hoaDon.ChiTietHoaDons.Remove(chiTietHoaDon);
        }

        // Cập nhật lại tổng tiền
        hoaDon.TongTien = hoaDon.ChiTietHoaDons.Sum(x => x.SoLuong * x.MovieObj.Price);
        
        // Lưu lại vào Session
        HttpContext.Session.Set<HoaDon>("HoaDon", hoaDon);
        
        return View("AddToCart", hoaDon);
    }
    
    return RedirectToAction("Index");
}
        // Hàm lưu file ảnh
        private async Task<string> SaveImageAsync(IFormFile file)
        {
            if (file == null || file.Length == 0) return null;

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" }.Contains(ext)) return null;

            var folder = Path.Combine(_env.WebRootPath, "images");
            Directory.CreateDirectory(folder);

            var fileName = Guid.NewGuid().ToString("N") + ext;
            using var stream = System.IO.File.Create(Path.Combine(folder, fileName));
            await file.CopyToAsync(stream);

            return "/images/" + fileName;
        }

        // GET: Movies
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Movies.Include(m => m.GenreObj);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Movies/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var movie = await _context.Movies
                .Include(m => m.GenreObj)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (movie == null) return NotFound();

            return View(movie);
        }

        // GET: Movies/Create
        public IActionResult Create()
        {
            ViewData["GenreID"] = new SelectList(_context.Genres, "ID", "Name");
            return View();
        }

        // POST: Movies/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Movie movie)
        {
            if (ModelState.IsValid)
            {
                // Lưu ảnh nếu có, không có thì dùng ảnh mặc định
                movie.PicturePath = await SaveImageAsync(movie.PictureUpload) ?? "/images/no-image.jpg";

                _context.Add(movie);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["GenreID"] = new SelectList(_context.Genres, "ID", "Name", movie.GenreID);
            return View(movie);
        }

        // GET: Movies/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var movie = await _context.Movies.FindAsync(id);
            if (movie == null) return NotFound();

            ViewData["GenreID"] = new SelectList(_context.Genres, "ID", "Name", movie.GenreID);
            return View(movie);
        }

        // POST: Movies/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Movie movie)
        {
            if (id != movie.ID) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    // Lấy thông tin phim cũ từ CSDL lên
                    var existingMovie = await _context.Movies.AsNoTracking().FirstOrDefaultAsync(m => m.ID == id);

                    // Nếu người dùng có chọn ảnh mới thì lưu ảnh mới
                    if (movie.PictureUpload != null)
                    {
                        movie.PicturePath = await SaveImageAsync(movie.PictureUpload);
                    }
                    else
                    {
                        // Nếu không chọn ảnh mới, giữ nguyên đường dẫn ảnh cũ
                        movie.PicturePath = existingMovie.PicturePath;
                    }

                    _context.Update(movie);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MovieExists(movie.ID)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["GenreID"] = new SelectList(_context.Genres, "ID", "Name", movie.GenreID);
            return View(movie);
        }

        // GET: Movies/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var movie = await _context.Movies
                .Include(m => m.GenreObj)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (movie == null) return NotFound();

            return View(movie);
        }

        // POST: Movies/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movie = await _context.Movies.FindAsync(id);
            if (movie != null)
            {
                _context.Movies.Remove(movie);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool MovieExists(int id)
        {
            return _context.Movies.Any(e => e.ID == id);
        }
    }
}