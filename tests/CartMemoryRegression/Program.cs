using GrubifyApi.Controllers;
using GrubifyApi.Models;
using Microsoft.AspNetCore.Mvc;

var controller = new CartController();
var userId = "memory-regression-" + Guid.NewGuid();
var request = new AddCartItemRequest { FoodItemId = 1, Quantity = 1 };
controller.AddItemToCart(userId, request); // warm the route before measuring
var before = GC.GetAllocatedBytesForCurrentThread();
for (var i = 0; i < 20; i++) controller.AddItemToCart(userId, request);
var allocated = GC.GetAllocatedBytesForCurrentThread() - before;
if (controller.GetCart(userId).Result is not OkObjectResult { Value: Cart cart }
    || cart.Items.Count != 1 || cart.Items[0].Quantity != 21)
    throw new Exception("Cart behavior regressed.");
if (allocated > 8 * 1024 * 1024)
    throw new Exception($"Cart allocated {allocated:N0} bytes for 20 adds; budget is 8 MiB. Check unused per-request buffers.");
Console.WriteLine($"PASS: cart quantity preserved; 20 adds allocated {allocated:N0} bytes (<8 MiB).");
