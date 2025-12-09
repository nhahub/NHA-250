using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Place_App.Core.Interfaces;
using Place_App.Web.Models;
using Place_App.Web.ViewModels;
using Place_App.Web.ViewModels.Shared;

namespace Place_App.Web.Controllers;

public class HomeController : Controller
{
    private readonly IWorkspaceRepository _workspaceRepository;
    private readonly ISiteSettingsRepository _siteSettingsRepository;
    private readonly ILogger<HomeController> _logger;

    public HomeController(
        IWorkspaceRepository workspaceRepository,
        ISiteSettingsRepository siteSettingsRepository,
        ILogger<HomeController> logger)
    {
        _workspaceRepository = workspaceRepository;
        _siteSettingsRepository = siteSettingsRepository;
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        var featuredWorkspaces = await _workspaceRepository.GetFeaturedAsync(6);
        var featuredCategories = await _workspaceRepository.GetFeaturedCategoriesAsync();
        var totalWorkspaces = await _workspaceRepository.GetTotalCountAsync();
        var cities = await _workspaceRepository.GetCitiesAsync();
        var siteSettings = await _siteSettingsRepository.GetAsync();

        var viewModel = new HomeIndexViewModel
        {
            FeaturedWorkspaces = featuredWorkspaces.Select(w => new WorkspaceCardViewModel
            {
                WorkspaceId = w.WorkspaceId,
                Name = w.Name,
                City = w.City,
                PrimaryImageUrl = w.PrimaryImageUrl,
                AvgRating = w.AvgRating,
                ReviewCount = w.ReviewCount,
                CategoryName = w.Category?.Name
            }).ToList(),
            FeaturedCategories = featuredCategories.Select(c => new CategoryViewModel
            {
                CategoryId = c.WorkspaceCategoryId,
                Name = c.Name,
                Slug = c.Slug,
                Description = c.Description,
                HeroImageUrl = c.HeroImageUrl
            }).ToList(),
            Stats = new DashboardStatsViewModel
            {
                TotalWorkspaces = totalWorkspaces,
                TotalCities = cities.Count(),
                //for markting purposes, assume each workspace has 10 happy customers 😂😂😂
                HappyCustomers = totalWorkspaces * 10
            },
            SiteSettings = new SiteSettingsViewModel
            {
                SupportEmail = siteSettings?.SupportEmail,
                InfoEmail = siteSettings?.InfoEmail,
                PhoneNumber = siteSettings?.PhoneNumber,
                Address = siteSettings?.Address,
                FacebookUrl = siteSettings?.FacebookUrl,
                TwitterUrl = siteSettings?.TwitterUrl,
                LinkedInUrl = siteSettings?.LinkedInUrl,
                InstagramUrl = siteSettings?.InstagramUrl
            }
        };

        return View(viewModel);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}

