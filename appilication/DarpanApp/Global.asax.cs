using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace DarpanApp
{
    // Note: For instructions on enabling IIS6 or IIS7 classic mode, 
    // visit http://go.microsoft.com/?LinkId=9394801

    public class MvcApplication : System.Web.HttpApplication
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }

        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            routes.MapRoute("index", "index.html", new { controller = "Home", action = "Index" });
            routes.MapRoute("index1", "v2.html", new { controller = "Home", action = "Index1" });
            routes.MapRoute("index2", "v3.html", new { controller = "Home", action = "Index2" });
            routes.MapRoute("index4", "curtains", new { controller = "Home", action = "Index3" });            

            //routes.MapRoute("innerpage-details1", "{PageTitle}", new { controller = "Home", action = "GetPageDetails" });
            routes.MapRoute("wallpapers", "wallpapers/index.html", new { controller = "Home", action = "Wallpaper" });
            routes.MapRoute("wallpapers-acknowledgement", "{name}/wallpapersbkp/acknowledgement.html", new { controller = "Home", action = "WallpaperThankyou" });

            routes.MapRoute("mattress-1", "mattress", new { controller = "Home", action = "Mattress" });
            routes.MapRoute("Mattress-Thankyou", "{name}/mattress/acknowledgement.html", new { controller = "Home", action = "MattressThankyou" });

            routes.MapRoute("mattress-exchange-offer-1", "mattress-exchange-offer", new { controller = "Home", action = "MattressExchangeOffer" });
            routes.MapRoute("mattress-exchange-offer-Thankyou", "{name}/mattress-exchange-offer/acknowledgement.html", new { controller = "Home", action = "MattressExchangeOfferThankyou" });

            routes.MapRoute("uphoslery", "uphoslery", new { controller = "Home", action = "Uphoslery" });
            routes.MapRoute("uphoslery-Thankyou", "{name}/uphoslery/acknowledgement.html", new { controller = "Home", action = "UphosleryThankyou" });
            routes.MapRoute("architects", "architects", new { controller = "Home", action = "Architects" });
            routes.MapRoute("architects-Thankyou", "{name}/architects/acknowledgement.html", new { controller = "Home", action = "ArchitectsThankyou" });
            routes.MapRoute("drapes", "drapes", new { controller = "Home", action = "Drapes" });
            routes.MapRoute("drapes-Thankyou", "{name}/drapes/acknowledgement.html", new { controller = "Home", action = "DrapesThankyou" });
            routes.MapRoute("nri-influencer", "nri-influencer", new { controller = "Home", action = "NriInfluencer" });
            routes.MapRoute("nri-influencer-Thankyou", "{name}/nri-influencer/acknowledgement.html", new { controller = "Home", action = "NriInfluencerThankyou" });
            routes.MapRoute("direct-campaign", "direct-campaign", new { controller = "Home", action = "DirectCampaign" });
            routes.MapRoute("direct-campaign-Thankyou", "{name}/direct-campaign/acknowledgement.html", new { controller = "Home", action = "DirectCampaignThankyou" });
            routes.MapRoute("nri-influencer-V2", "nri-influencer-V2", new { controller = "Home", action = "NriInfluencer2016" });
            routes.MapRoute("nri-influencer-V2-Thankyou", "{name}/nri-influencer-V2/acknowledgement.html", new { controller = "Home", action = "NriInfluencer2016Thankyou" });
            //beddingsolution
            routes.MapRoute("bedding-solution", "beddingsolution", new { controller = "Home", action = "BeddingSolution" });
            routes.MapRoute("beddingsolution-Thankyou", "{name}/{id}/beddingsolution/acknowledgement.html", new { controller = "Home", action = "BeddingSolutionThankyou" });
            //homefurnishingsoffers
            routes.MapRoute("homefurnishingsoffers", "home-furnishings-offers", new { controller = "Home", action = "homefurnishingsoffers" });
            routes.MapRoute("home-furnishings-offers-Thankyou", "{name}/{id}/homefurnishingsoffers/acknowledgement.html", new { controller = "Home", action = "homefurnishingsoffersThankyou" });

            routes.MapRoute("architects-int-designers", "architects-int-designers", new { controller = "Home", action = "ArchitectsIntDesigners" });
            routes.MapRoute("architects-int-designers-Thankyou", "{name}/architects-int-designers/acknowledgement.html", new { controller = "Home", action = "ArchitectsIntDesignersThankyou" });

            routes.MapRoute("corporate-gifting", "corporate-gifting", new { controller = "Home", action = "CorporateGifting" });
            routes.MapRoute("corporate-gifting-Thankyou", "{name}/corporate-gifting/acknowledgement.html", new { controller = "Home", action = "CorporateGiftingThankyou" });

            routes.MapRoute("diwali", "diwali", new { controller = "Home", action = "Diwali" });
            routes.MapRoute("diwali-Thankyou", "{name}/diwali/acknowledgement.html", new { controller = "Home", action = "DiwaliThankyou" });

            routes.MapRoute("bedding-solution1", "beddingsolution1", new { controller = "Home", action = "BeddingSolution1" });
            routes.MapRoute("bs-Thankyou", "{name}/beddingsolution1/beddingsolution-acknowledgement.html", new { controller = "Home", action = "BeddingSolutionThankyou1" });

            routes.MapRoute("crockery", "crockery", new { controller = "Home", action = "Crockery" });
            routes.MapRoute("crockery-Thankyou", "{name}/crockery/acknowledgement.html", new { controller = "Home", action = "CrockeryThankyou" });
            routes.MapRoute("homes", "homes", new { controller = "Home", action = "NewHome" });
            routes.MapRoute("homes-Thankyou", "{name}/homes/acknowledgement.html", new { controller = "Home", action = "NewHomeThankyou" });            

            routes.MapRoute("Thankyou", "{name}/acknowledgement.html", new { controller = "Home", action = "Thankyou" });
            routes.MapRoute("Thankyou1", "{name}/acknowledgement1.html", new { controller = "Home", action = "Thankyou1" });
            routes.MapRoute("Thankyou2", "{name}/acknowledgement2.html", new { controller = "Home", action = "Thankyou2" });
            routes.MapRoute("Thankyou3", "curtains/{name}/acknowledgement.html", new { controller = "Home", action = "Thankyou3" });
            routes.MapRoute("EnquiryForm", "enquiryform.html", new { controller = "Home", action = "EnquiryForm" });
            routes.MapRoute("EnquiryForm2", "enquiryform2.html", new { controller = "Home", action = "EnquiryForm2" });

            routes.MapRoute("blog-enquiry-form", "blog-enquiry-form.html", new { controller = "Home", action = "BlogEnquiryForm" });
            routes.MapRoute("blog-acknowledgement", "blog-acknowledgement.html", new { controller = "Home", action = "BlogThankyou" });

            //New Home Styling Campaign
            routes.MapRoute("new-home-styling", "new-home-styling", new { controller = "Home", action = "NewHomeStylingCampaign" });
            routes.MapRoute("new-home-styling-Thankyou", "{name}/new-home-styling/acknowledgement.html", new { controller = "Home", action = "NewHomeStylingCampaignThankyou" });

            //CurtainOffers
            routes.MapRoute("curtains-offer", "curtains-offer", new { controller = "Home", action = "CurtainOffers" });
            routes.MapRoute("curtains-offer-Thankyou1", "{name}/curtains-offer/acknowledgement.html", new { controller = "Home", action = "CurtainsOfferThankyou" });

            //prebook
            routes.MapRoute("prebook1", "prebook/", new { controller = "PrebookLanding", action = "Index" });
            routes.MapRoute("prebook-Thankyou1", "{name}/prebook/acknowledgement.html", new { controller = "PrebookLanding", action = "PrebookThankyou" });

            //Darpancurtains
            routes.MapRoute("curtain-fabrics-offer", "curtain-fabrics-offer", new { controller = "Home", action = "Darpancurtains" });
            routes.MapRoute("curtain-fabrics-offer-thankyou", "{name}/curtain-fabrics-offer/acknowledgement.html", new { controller = "Home", action = "DarpancurtainsThankyou" });


            //Darpan Window 
            routes.MapRoute("window-blinds", "window-blinds", new { controller = "Home", action = "DarpanWindowsblinds" });
            routes.MapRoute("window-blinds-thankyou", "{name}/window-blinds/acknowledgement.html", new { controller = "Home", action = "DarpanWindowsblindsThankyou" });

            //SofaFabric
            routes.MapRoute("sofa-fabric", "sofa-fabric", new { controller = "Home", action = "SofaFabric" });
            routes.MapRoute("sofa-fabric-Thankyou1", "{name}/sofa-fabric/acknowledgement.html", new { controller = "Home", action = "SofaFabricThankyou" });

            //Wallpapers2022

            routes.MapRoute("wallpapers2022", "wallpapers", new { controller = "Home", action = "Wallpapers2022" });
            routes.MapRoute("wallpapers2022-acknowledgement", "{name}/wallpapers/acknowledgement.html", new { controller = "Home", action = "Wallpapers2022Thankyou" });

            routes.MapRoute("BookHomeVisit", "BookHomeVisit", new { controller = "Home", action = "BookHomeVisit" });
            routes.MapRoute("BookHomeVisit-acknowledgement", "{name}/{id}/BookHomeVisit/acknowledgement.html", new { controller = "Home", action = "BookHomeVisitThankyou" });

            //BedSheet_Offer
            
            routes.MapRoute("bedsheets", "bedsheets", new { controller = "Home", action = "bedsheetsoffers" });
            routes.MapRoute("bedsheets-Thankyou", "{name}/bedsheets/acknowledgement.html", new { controller = "Home", action = "bedsheetsoffersThankyou" });
            routes.MapRoute("combooffers", "combooffer", new { controller = "Home", action = "combooffers" });
            routes.MapRoute("combooffers-Thankyou", "{name}/combooffer/acknowledgement.html", new { controller = "Home", action = "combooffersThankyou" });

            routes.MapRoute("Mattressoffer", "Mattress-offer", new { controller = "Home", action = "Mattressoffers" });
            routes.MapRoute("Mattressoffer-Thankyou", "{name}/Mattress-offers/acknowledgement.html", new { controller = "Home", action = "MattressoffersThankyou" });
            routes.MapRoute("newHomeOwner", "newhomeowner", new { controller = "Home", action = "NewHomeOwners" });
            routes.MapRoute("NewHomeOwner-Thankyou", "{name}/newHomeOwner/acknowledgement.html", new { controller = "Home", action = "NewHomeOwnersThankyou" });

            routes.MapRoute(
                "Default", // Route name
                "{controller}/{action}/{id}", // URL with parameters
                new { controller = "Home", action = "Index", id = UrlParameter.Optional } // Parameter defaults
            );

        }

        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();

            // Use LocalDB for Entity Framework by default
            Database.DefaultConnectionFactory = new SqlConnectionFactory(@"Data Source=(localdb)\v11.0; Integrated Security=True; MultipleActiveResultSets=True");

            RegisterGlobalFilters(GlobalFilters.Filters);
            RegisterRoutes(RouteTable.Routes);
        }
    }
}