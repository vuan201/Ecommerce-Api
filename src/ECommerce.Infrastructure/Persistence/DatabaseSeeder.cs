using ECommerce.Domain.Entities.Cart;
using ECommerce.Domain.Entities.Catalog;
using ECommerce.Domain.Entities.Identity;
using ECommerce.Domain.Entities.Orders;
using ECommerce.Domain.Entities.Reviews;
using ECommerce.Domain.Enums;
using ECommerce.Domain.ValueObjects;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Persistence;

public class DatabaseSeeder
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole<Guid>> _roleManager;

    public DatabaseSeeder(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole<Guid>> roleManager)
    {
        _context = context;
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public async Task SeedAsync()
    {
        await SeedRolesAsync();
        await SeedAdminAsync();
        await SeedCategoriesAsync();
        await SeedSellersAsync();
        await SeedProductsAsync();
        await SeedCustomersAsync();
        await SeedOrdersAsync();
        await SeedReviewsAsync();
    }

    private async Task SeedRolesAsync()
    {
        string[] roles = ["Admin", "Seller", "Customer"];
        foreach (var role in roles)
        {
            if (!await _roleManager.RoleExistsAsync(role))
                await _roleManager.CreateAsync(new IdentityRole<Guid>(role));
        }
    }

    private async Task SeedAdminAsync()
    {
        const string email = "admin@ecommerce.vn";
        if (await _userManager.FindByEmailAsync(email) is not null) return;

        var admin = ApplicationUser.Create(email, "admin");
        await _userManager.CreateAsync(admin, "Admin@123456");
        await _userManager.AddToRoleAsync(admin, "Admin");

        _context.UserProfiles.Add(UserProfile.Create(admin.Id));
        await _context.SaveChangesAsync();
    }

    private async Task SeedCategoriesAsync()
    {
        if (await _context.Categories.AnyAsync()) return;

        var electronics = Category.Create("Điện tử", "dien-tu", null, "Thiết bị điện tử công nghệ");
        electronics.Update(electronics.Name, electronics.Slug, electronics.Description, 1);

        var fashion = Category.Create("Thời trang", "thoi-trang", null, "Thời trang nam nữ cao cấp");
        fashion.Update(fashion.Name, fashion.Slug, fashion.Description, 2);

        var household = Category.Create("Đồ gia dụng", "do-gia-dung", null, "Đồ dùng gia đình tiện ích");
        household.Update(household.Name, household.Slug, household.Description, 3);

        var books = Category.Create("Sách & Văn phòng phẩm", "sach-van-phong-pham", null, "Sách và văn phòng phẩm");
        books.Update(books.Name, books.Slug, books.Description, 4);

        _context.Categories.AddRange(electronics, fashion, household, books);
        await _context.SaveChangesAsync();

        var phone = Category.Create("Điện thoại", "dien-thoai", electronics.Id, "Điện thoại thông minh các loại");
        phone.Update(phone.Name, phone.Slug, phone.Description, 1);

        var laptop = Category.Create("Laptop & Máy tính", "laptop-may-tinh", electronics.Id, "Laptop và máy tính xách tay");
        laptop.Update(laptop.Name, laptop.Slug, laptop.Description, 2);

        var audio = Category.Create("Tai nghe & Âm thanh", "tai-nghe-am-thanh", electronics.Id, "Tai nghe và thiết bị âm thanh");
        audio.Update(audio.Name, audio.Slug, audio.Description, 3);

        var menFashion = Category.Create("Thời trang nam", "thoi-trang-nam", fashion.Id, "Thời trang dành cho nam giới");
        menFashion.Update(menFashion.Name, menFashion.Slug, menFashion.Description, 1);

        var womenFashion = Category.Create("Thời trang nữ", "thoi-trang-nu", fashion.Id, "Thời trang dành cho nữ giới");
        womenFashion.Update(womenFashion.Name, womenFashion.Slug, womenFashion.Description, 2);

        _context.Categories.AddRange(phone, laptop, audio, menFashion, womenFashion);
        await _context.SaveChangesAsync();
    }

    private async Task SeedSellersAsync()
    {
        const string firstEmail = "seller1@ecommerce.vn";
        if (await _userManager.FindByEmailAsync(firstEmail) is not null) return;

        var sellers = new[]
        {
            (email: "seller1@ecommerce.vn", userName: "techshop_vn",    firstName: "TechShop",  lastName: "Vietnam"),
            (email: "seller2@ecommerce.vn", userName: "fashion_house",   firstName: "Fashion",   lastName: "House"),
        };

        foreach (var (email, userName, firstName, lastName) in sellers)
        {
            var user = ApplicationUser.Create(email, userName);
            await _userManager.CreateAsync(user, "Seller@123456");
            await _userManager.AddToRoleAsync(user, "Seller");

            var profile = UserProfile.Create(user.Id);
            profile.Update(firstName, lastName, null, null);
            _context.UserProfiles.Add(profile);
        }

        await _context.SaveChangesAsync();
    }

    private async Task SeedProductsAsync()
    {
        if (await _context.Products.AnyAsync()) return;

        var seller1 = (await _userManager.FindByEmailAsync("seller1@ecommerce.vn"))!;
        var seller2 = (await _userManager.FindByEmailAsync("seller2@ecommerce.vn"))!;

        var phoneCat    = await _context.Categories.FirstAsync(c => c.Slug == "dien-thoai");
        var laptopCat   = await _context.Categories.FirstAsync(c => c.Slug == "laptop-may-tinh");
        var audioCat    = await _context.Categories.FirstAsync(c => c.Slug == "tai-nghe-am-thanh");
        var menCat      = await _context.Categories.FirstAsync(c => c.Slug == "thoi-trang-nam");
        var womenCat    = await _context.Categories.FirstAsync(c => c.Slug == "thoi-trang-nu");
        var householdCat = await _context.Categories.FirstAsync(c => c.Slug == "do-gia-dung");
        var booksCat    = await _context.Categories.FirstAsync(c => c.Slug == "sach-van-phong-pham");

        var products = new[]
        {
            Product.Create("iPhone 15 Pro 256GB", "iphone-15-pro-256gb",
                "iPhone 15 Pro với chip A17 Pro, camera 48MP, thiết kế titan cao cấp.",
                new Money(28_990_000m), 50, phoneCat.Id, seller1.Id),

            Product.Create("Samsung Galaxy S24 Ultra", "samsung-galaxy-s24-ultra",
                "Samsung Galaxy S24 Ultra với S Pen tích hợp, camera 200MP, AI thông minh.",
                new Money(22_990_000m), 45, phoneCat.Id, seller1.Id),

            Product.Create("Xiaomi 14 8GB/256GB", "xiaomi-14-8gb-256gb",
                "Xiaomi 14 với chip Snapdragon 8 Gen 3, camera Leica chuyên nghiệp, sạc nhanh 90W.",
                new Money(16_990_000m), 60, phoneCat.Id, seller1.Id),

            Product.Create("MacBook Air M3 16GB/256GB", "macbook-air-m3-16gb-256gb",
                "MacBook Air chip M3 mạnh mẽ, màn hình Liquid Retina 13.6 inch, pin 18 giờ.",
                new Money(32_990_000m), 25, laptopCat.Id, seller1.Id),

            Product.Create("Dell XPS 15 2024 32GB/1TB", "dell-xps-15-2024-32gb-1tb",
                "Dell XPS 15 màn hình OLED 4K, Intel Core Ultra 9, RTX 4060, thiết kế premium.",
                new Money(38_990_000m), 20, laptopCat.Id, seller1.Id),

            Product.Create("AirPods Pro 2nd Generation", "airpods-pro-2nd-generation",
                "AirPods Pro thế hệ 2 với chip H2, chống ồn chủ động, âm thanh không gian, chống nước IP54.",
                new Money(6_990_000m), 80, audioCat.Id, seller1.Id),

            Product.Create("Sony WH-1000XM5", "sony-wh-1000xm5",
                "Tai nghe Sony WH-1000XM5 chống ồn hàng đầu thế giới, pin 30 giờ, âm thanh Hi-Res.",
                new Money(8_490_000m), 35, audioCat.Id, seller1.Id),

            Product.Create("Áo Polo Lacoste Classic Fit", "ao-polo-lacoste-classic-fit",
                "Áo polo Lacoste chất liệu petit piqué 100% cotton, form classic fit thoải mái.",
                new Money(1_890_000m), 100, menCat.Id, seller2.Id),

            Product.Create("Quần Jean Levi's 511 Slim Fit", "quan-jean-levis-511-slim-fit",
                "Quần jean Levi's 511 form slim fit, co giãn 4 chiều, màu xanh đậm cổ điển.",
                new Money(1_290_000m), 120, menCat.Id, seller2.Id),

            Product.Create("Áo Sơ Mi Oxford Nam Dài Tay", "ao-so-mi-oxford-nam-dai-tay",
                "Áo sơ mi Oxford nam chất liệu cotton premium, không nhăn, phù hợp công sở.",
                new Money(590_000m), 200, menCat.Id, seller2.Id),

            Product.Create("Váy Liền Thân Floral Maxi", "vay-lien-than-floral-maxi",
                "Váy liền thân họa tiết hoa nhẹ nhàng, dài maxi, chất voan cao cấp thoáng mát.",
                new Money(690_000m), 150, womenCat.Id, seller2.Id),

            Product.Create("Áo Blouse Nữ Công Sở Tay Dài", "ao-blouse-nu-cong-so-tay-dai",
                "Áo blouse nữ chất liệu lụa mềm mại, form suông thanh lịch cho văn phòng.",
                new Money(490_000m), 180, womenCat.Id, seller2.Id),

            Product.Create("Nồi Cơm Điện Panasonic SR-HL18 1.8L", "noi-com-dien-panasonic-sr-hl18",
                "Nồi cơm điện Panasonic 1.8L, nấu nhanh, giữ ấm 24h, lòng nồi chống dính cao cấp.",
                new Money(1_890_000m), 75, householdCat.Id, seller1.Id),

            Product.Create("Máy Xay Sinh Tố Philips HR2041", "may-xay-sinh-to-philips-hr2041",
                "Máy xay sinh tố Philips 500W, lưỡi dao inox siêu bền, cốc 1.25L chịu nhiệt.",
                new Money(890_000m), 90, householdCat.Id, seller1.Id),

            Product.Create("Đắc Nhân Tâm (Bìa Cứng Cao Cấp)", "dac-nhan-tam-bia-cung",
                "Cuốn sách kinh điển về nghệ thuật giao tiếp của Dale Carnegie. Bản dịch chuẩn, bìa cứng.",
                new Money(89_000m), 500, booksCat.Id, seller2.Id),
        };

        _context.Products.AddRange(products);
        await _context.SaveChangesAsync();

        // Ảnh placeholder cho mỗi sản phẩm
        var images = products.Select(p =>
            ProductImage.Create(p.Id, "https://placehold.co/1200x1200/png", $"seed/{p.Slug}", true, 0));
        _context.ProductImages.AddRange(images);

        // Biến thể màu sắc cho 3 dòng điện thoại
        var phones = products[..3];
        var colorVariants = new[]
        {
            ("Den",   "Đen",        0m),
            ("Trang", "Trắng",      0m),
            ("Xanh",  "Titan Xanh", 500_000m),
        };

        var skuPrefixes = new[] { "IP15PRO", "SGS24U", "XIAO14" };

        for (var i = 0; i < phones.Length; i++)
        {
            var product = phones[i];
            var prefix  = skuPrefixes[i];
            foreach (var (code, name, premium) in colorVariants)
            {
                _context.ProductVariants.Add(ProductVariant.Create(
                    product.Id, name, $"{prefix}-{code}",
                    new Money(product.BasePrice.Amount + premium), 15));
            }
        }

        await _context.SaveChangesAsync();
    }

    private async Task SeedCustomersAsync()
    {
        const string firstEmail = "an.nguyen@gmail.com";
        if (await _userManager.FindByEmailAsync(firstEmail) is not null) return;

        var customers = new[]
        {
            (email: "an.nguyen@gmail.com",  userName: "an.nguyen",  firstName: "Văn An",   lastName: "Nguyễn",
             name: "Nguyễn Văn An",   phone: "0901234567",
             line1: "123 Lê Lợi",           ward: "Phường Bến Nghé",    district: "Quận 1",              province: "TP. Hồ Chí Minh"),

            (email: "binh.tran@gmail.com",  userName: "binh.tran",  firstName: "Thị Bình", lastName: "Trần",
             name: "Trần Thị Bình",  phone: "0912345678",
             line1: "456 Hoàn Kiếm",        ward: "Phường Tràng Tiền", district: "Quận Hoàn Kiếm",      province: "Hà Nội"),

            (email: "chau.le@gmail.com",    userName: "chau.le",    firstName: "Minh Châu", lastName: "Lê",
             name: "Lê Minh Châu",   phone: "0923456789",
             line1: "789 Trần Phú",         ward: "Phường Hải Châu 1",  district: "Quận Hải Châu",      province: "Đà Nẵng"),
        };

        foreach (var c in customers)
        {
            var user = ApplicationUser.Create(c.email, c.userName);
            await _userManager.CreateAsync(user, "Customer@123456");
            await _userManager.AddToRoleAsync(user, "Customer");

            var profile = UserProfile.Create(user.Id);
            profile.Update(c.firstName, c.lastName, null, null);
            _context.UserProfiles.Add(profile);

            _context.Addresses.Add(Address.Create(
                user.Id, c.name, c.phone,
                c.line1, c.ward, c.district, c.province, isDefault: true));
        }

        await _context.SaveChangesAsync();
    }

    private async Task SeedOrdersAsync()
    {
        if (await _context.Orders.AnyAsync()) return;

        var c1 = (await _userManager.FindByEmailAsync("an.nguyen@gmail.com"))!;
        var c2 = (await _userManager.FindByEmailAsync("binh.tran@gmail.com"))!;
        var c3 = (await _userManager.FindByEmailAsync("chau.le@gmail.com"))!;

        var addr1 = await _context.Addresses.FirstAsync(a => a.UserId == c1.Id);
        var addr2 = await _context.Addresses.FirstAsync(a => a.UserId == c2.Id);
        var addr3 = await _context.Addresses.FirstAsync(a => a.UserId == c3.Id);

        var iphone  = await _context.Products.FirstAsync(p => p.Slug == "iphone-15-pro-256gb");
        var samsung = await _context.Products.FirstAsync(p => p.Slug == "samsung-galaxy-s24-ultra");
        var macbook = await _context.Products.FirstAsync(p => p.Slug == "macbook-air-m3-16gb-256gb");
        var airpods = await _context.Products.FirstAsync(p => p.Slug == "airpods-pro-2nd-generation");
        var shirt   = await _context.Products.FirstAsync(p => p.Slug == "ao-so-mi-oxford-nam-dai-tay");

        var shipping   = new Money(30_000m);
        var noDiscount = Money.Zero();

        // Customer 1 — Order 1: Delivered
        var cart1 = BuildCart(c1.Id, (iphone, 1));
        var order1 = Order.CreateFromCart(cart1, c1.Id, addr1.Id, shipping, noDiscount);
        order1.UpdateStatus(OrderStatus.Confirmed);
        order1.UpdateStatus(OrderStatus.Processing);
        order1.UpdateStatus(OrderStatus.Shipped);
        order1.UpdateStatus(OrderStatus.Delivered);

        // Customer 1 — Order 2: Processing
        var cart2 = BuildCart(c1.Id, (airpods, 2));
        var order2 = Order.CreateFromCart(cart2, c1.Id, addr1.Id, shipping, noDiscount);
        order2.UpdateStatus(OrderStatus.Confirmed);
        order2.UpdateStatus(OrderStatus.Processing);

        // Customer 2 — Order 3: Delivered
        var cart3 = BuildCart(c2.Id, (samsung, 1), (shirt, 2));
        var order3 = Order.CreateFromCart(cart3, c2.Id, addr2.Id, shipping, noDiscount);
        order3.UpdateStatus(OrderStatus.Confirmed);
        order3.UpdateStatus(OrderStatus.Processing);
        order3.UpdateStatus(OrderStatus.Shipped);
        order3.UpdateStatus(OrderStatus.Delivered);

        // Customer 2 — Order 4: Cancelled
        var cart4 = BuildCart(c2.Id, (macbook, 1));
        var order4 = Order.CreateFromCart(cart4, c2.Id, addr2.Id, shipping, noDiscount);
        order4.Cancel("Khách hàng đổi ý không muốn mua nữa.");

        // Customer 3 — Order 5: Pending
        var cart5 = BuildCart(c3.Id, (macbook, 1));
        var order5 = Order.CreateFromCart(cart5, c3.Id, addr3.Id, shipping, noDiscount);

        _context.Orders.AddRange(order1, order2, order3, order4, order5);
        await _context.SaveChangesAsync();
    }

    private async Task SeedReviewsAsync()
    {
        if (await _context.Reviews.AnyAsync()) return;

        var c1 = (await _userManager.FindByEmailAsync("an.nguyen@gmail.com"))!;
        var c2 = (await _userManager.FindByEmailAsync("binh.tran@gmail.com"))!;
        var c3 = (await _userManager.FindByEmailAsync("chau.le@gmail.com"))!;

        var iphone  = await _context.Products.FirstAsync(p => p.Slug == "iphone-15-pro-256gb");
        var samsung = await _context.Products.FirstAsync(p => p.Slug == "samsung-galaxy-s24-ultra");
        var macbook = await _context.Products.FirstAsync(p => p.Slug == "macbook-air-m3-16gb-256gb");

        var reviews = new[]
        {
            Review.Create(iphone.Id,  c1.Id, 5, "Tuyệt vời!",              "Camera chụp xuất sắc, máy mượt mà, đáng đồng tiền.", true),
            Review.Create(iphone.Id,  c2.Id, 4, "Rất tốt",                 "Máy chạy nhanh, pin tốt hơn đời trước. Hơi nóng khi gaming.", true),
            Review.Create(iphone.Id,  c3.Id, 5, "Mua lần 3, vẫn ổn",      "Apple không bao giờ làm mình thất vọng. Highly recommend!", false),

            Review.Create(samsung.Id, c1.Id, 4, "Galaxy S24 Ultra xịn",    "S Pen tiện dụng, camera zoom xa ngon. Hơi to nhưng chấp nhận được.", true),
            Review.Create(samsung.Id, c2.Id, 5, "Đỉnh cao Android",        "Chiếc Android ngon nhất tôi từng dùng. AI features rất hữu ích.", true),
            Review.Create(samsung.Id, c3.Id, 4, "Chất lượng tốt",          "Màn hình đẹp, sắc nét. Giá hơi cao nhưng xứng đáng.", false),

            Review.Create(macbook.Id, c1.Id, 5, "MacBook Air M3 hoàn hảo", "Chip M3 nhanh kinh khủng, pin 18 tiếng là sự thật, mỏng nhẹ.", true),
            Review.Create(macbook.Id, c2.Id, 5, "Mua cho vợ làm văn phòng","Vợ dùng rất hài lòng, máy mát, không ồn, pin lâu.", false),
            Review.Create(macbook.Id, c3.Id, 4, "Tốt nhưng RAM hạn chế",   "16GB RAM hơi ít khi mở nhiều tab. Nên chọn bản 24GB.", false),
        };

        _context.Reviews.AddRange(reviews);
        await _context.SaveChangesAsync();

        await UpdateProductRatingAsync(iphone.Id);
        await UpdateProductRatingAsync(samsung.Id);
        await UpdateProductRatingAsync(macbook.Id);
    }

    private async Task UpdateProductRatingAsync(Guid productId)
    {
        var productReviews = await _context.Reviews
            .Where(r => r.ProductId == productId)
            .ToListAsync();

        if (productReviews.Count == 0) return;

        var product = await _context.Products.FindAsync(productId);
        if (product is null) return;

        product.UpdateRating(productReviews.Average(r => r.Rating), productReviews.Count);
        await _context.SaveChangesAsync();
    }

    private static Cart BuildCart(Guid userId, params (Product product, int qty)[] items)
    {
        var cart = new Cart { UserId = userId };
        foreach (var (product, qty) in items)
        {
            cart.AddItem(new CartItem
            {
                ProductId   = product.Id,
                ProductName = product.Name,
                UnitPrice   = product.BasePrice,
                Quantity    = qty,
                ImageUrl    = string.Empty,
                Slug        = product.Slug,
            });
        }
        return cart;
    }
}
