using GestaoAdmins.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestaoAdmins.Controllers;

[Authorize(Roles = "Admin")]
public class AdminsController : Controller
{
    private readonly UserManager<IdentityUser> _userManager;

    public AdminsController(UserManager<IdentityUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var utilizadores = await _userManager.Users
            .OrderBy(utilizador => utilizador.Email)
            .ToListAsync();

        var administradores = new HashSet<string>();
        foreach (var utilizador in utilizadores)
        {
            if (await _userManager.IsInRoleAsync(utilizador, "Admin"))
            {
                administradores.Add(utilizador.Id);
            }
        }

        ViewBag.Administradores = administradores;
        return View(utilizadores);
    }

    public IActionResult Create()
    {
        return View(new NovoAdminViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(NovoAdminViewModel modelo)
    {
        if (!ModelState.IsValid)
        {
            return View(modelo);
        }

        var utilizadorExistente = await _userManager.FindByEmailAsync(modelo.Email);
        if (utilizadorExistente != null)
        {
            ModelState.AddModelError(nameof(modelo.Email),
                "Já existe uma conta com este endereço de correio eletrónico.");
            return View(modelo);
        }

        var utilizador = new IdentityUser
        {
            UserName = modelo.Email,
            Email = modelo.Email,
            EmailConfirmed = true
        };

        var resultado = await _userManager.CreateAsync(utilizador, modelo.Password);
        if (!resultado.Succeeded)
        {
            foreach (var erro in resultado.Errors)
            {
                ModelState.AddModelError(string.Empty, erro.Description);
            }

            return View(modelo);
        }

        await _userManager.AddToRoleAsync(utilizador, "Admin");
        TempData["Mensagem"] = "Administrador criado com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Promover(string id)
    {
        var utilizador = await _userManager.FindByIdAsync(id);
        if (utilizador == null)
        {
            return NotFound();
        }

        if (!await _userManager.IsInRoleAsync(utilizador, "Admin"))
        {
            await _userManager.AddToRoleAsync(utilizador, "Admin");
            TempData["Mensagem"] = "Utilizador promovido a administrador.";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Remover(string id)
    {
        var utilizadorAtual = await _userManager.GetUserAsync(User);
        if (utilizadorAtual == null)
        {
            return Challenge();
        }

        if (utilizadorAtual.Id == id)
        {
            TempData["Erro"] = "Não pode remover as suas próprias permissões de administrador.";
            return RedirectToAction(nameof(Index));
        }

        var utilizador = await _userManager.FindByIdAsync(id);
        if (utilizador == null)
        {
            return NotFound();
        }

        if (await _userManager.IsInRoleAsync(utilizador, "Admin"))
        {
            await _userManager.RemoveFromRoleAsync(utilizador, "Admin");
            TempData["Mensagem"] = "Permissões de administrador removidas.";
        }

        return RedirectToAction(nameof(Index));
    }
}
