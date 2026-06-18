using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using BulkyBooks.Data;
using BulkyBooks.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;


namespace BulkyBooks.Controllers;

public class CartController : Controller
{
    private readonly ApplicationDbContext _db;

    public CartController(ApplicationDbContext db)
    {
        _db = db;
    }

    private string GetUserId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier);
    }

    public IActionResult Index()
    {
        var userId = GetUserId();

        var cart = _db.ShoppingCarts
                        .FirstOrDefault(c => c.UserId == userId && c.IsDeleted == false);

        if (cart == null)
            return View(new List<CartDetail>());

        var items = _db.CartDetails
                       .Include(cd => cd.Book)
                       .Where(cd => cd.ShoppingCartId == cart.Id)
                       .ToList();

        return View(items);
    }

    public IActionResult AddToCart(int bookId)
    {
        var userId = GetUserId();

        // 1. Get or create shopping cart
        var cart = _db.ShoppingCarts
                      .FirstOrDefault(c => c.UserId == userId && c.IsDeleted == false);

        if (cart == null)
        {
            cart = new shoppingCart
            {
                UserId = userId,
                Title = "User Cart"
            };

            _db.ShoppingCarts.Add(cart);
            _db.SaveChanges();
        }

        // 2. Check if the book is already in cart
        var cartItem = _db.CartDetails
                          .FirstOrDefault(cd => cd.ShoppingCartId == cart.Id && cd.BookId == bookId);

        if (cartItem == null)
        {
            cartItem = new CartDetail
            {
                ShoppingCartId = cart.Id,
                BookId = bookId,
                Quantity = 1
            };

            _db.CartDetails.Add(cartItem);
        }
        else
        {
            cartItem.Quantity++;
        }

        _db.SaveChanges();

        return RedirectToAction("Index");
    }

    public IActionResult Remove(int id)
    {
        var item = _db.CartDetails.Find(id);

        if (item != null)
        {
            _db.CartDetails.Remove(item);
            _db.SaveChanges();
        }

        return RedirectToAction("Index");
    }
}
