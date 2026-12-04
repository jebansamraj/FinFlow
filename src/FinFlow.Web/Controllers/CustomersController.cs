using FinFlow.Web.Models;
using FinFlow.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace FinFlow.Web.Controllers;

public sealed class CustomersController(ICustomerService customers) : Controller
{
    public async Task<IActionResult> Index(
        string? search, CustomerStatus? status, CancellationToken cancellationToken)
    {
        ViewBag.Search = search;
        ViewBag.Status = status;
        return View(await customers.SearchAsync(search, status, cancellationToken));
    }

    public IActionResult Create() => View(new Customer());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Customer customer, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return View(customer);

        try
        {
            await customers.CreateAsync(customer, cancellationToken);
            TempData["Success"] = "Customer onboarding record created.";
            return RedirectToAction(nameof(Index));
        }
        catch (Microsoft.EntityFrameworkCore.DbUpdateException)
        {
            ModelState.AddModelError(string.Empty, "Email or identity reference already exists.");
            return View(customer);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int id, CustomerStatus status, CancellationToken cancellationToken)
    {
        var updated = await customers.UpdateStatusAsync(id, status, cancellationToken);
        if (!updated) return NotFound();

        TempData["Success"] = "Customer status updated.";
        return RedirectToAction(nameof(Index));
    }
}
