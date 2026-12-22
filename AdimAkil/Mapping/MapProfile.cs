using AdimAkil.Models;
using AdimAkil.Repositories;
using AdimAkil.Repositories.Criteria;
using AdimAkil.Services;
using AdimAkil.ViewModels;
using AutoMapper;

namespace AdimAkil.Mapping
{
    public class MapProfile : Profile
    {
        public MapProfile()
        {
            CreateMap<Brand, BrandViewModel>()
                .ForMember(d => d.CarCount, o => o.MapFrom(s => s.Cars.Count))
                .ForMember(d => d.CarColors, o => o.MapFrom(s => s.Cars.Select(c => c.ColorHex).Take(8).ToList()));
            CreateMap<BrandViewModel, Brand>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.Cars, o => o.Ignore());

            CreateMap<Category, CategoryViewModel>()
                .ForMember(d => d.CarCount, o => o.MapFrom(s => s.Cars.Count));
            CreateMap<CategoryViewModel, Category>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.Cars, o => o.Ignore());

            CreateMap<Location, LocationViewModel>()
                .ForMember(d => d.CarCount, o => o.MapFrom(s => s.Cars.Count));
            CreateMap<LocationViewModel, Location>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.Cars, o => o.Ignore())
                .ForMember(d => d.Code, o => o.MapFrom(s => string.IsNullOrWhiteSpace(s.Code) ? null : s.Code.Trim().ToUpperInvariant()));

            CreateMap<Car, CarVisualViewModel>()
                .ForMember(d => d.Title, o => o.MapFrom(s => s.FullName));

            CreateMap<Car, CarCardViewModel>()
                .ForMember(d => d.BrandName, o => o.MapFrom(s => s.Brand != null ? s.Brand.Name : ""))
                .ForMember(d => d.CategoryName, o => o.MapFrom(s => s.Category != null ? s.Category.Name : ""))
                .ForMember(d => d.CategoryIcon, o => o.MapFrom(s => s.Category != null ? s.Category.Icon : null))
                .ForMember(d => d.CategorySlug, o => o.MapFrom(s => s.Category != null ? s.Category.Slug : null))
                .ForMember(d => d.LocationName, o => o.MapFrom(s => s.CurrentLocation != null ? s.CurrentLocation.Name : null))
                .ForMember(d => d.LocationCity, o => o.MapFrom(s => s.CurrentLocation != null ? s.CurrentLocation.City : null))
                .ForMember(d => d.Visual, o => o.MapFrom(s => s))
                .ForMember(d => d.DetailQuery, o => o.Ignore());

            CreateMap<Car, CarDetailViewModel>()
                .ForMember(d => d.BrandName, o => o.MapFrom(s => s.Brand != null ? s.Brand.Name : ""))
                .ForMember(d => d.BrandCountry, o => o.MapFrom(s => s.Brand != null ? s.Brand.Country : null))
                .ForMember(d => d.CategoryName, o => o.MapFrom(s => s.Category != null ? s.Category.Name : ""))
                .ForMember(d => d.CategoryIcon, o => o.MapFrom(s => s.Category != null ? s.Category.Icon : null))
                .ForMember(d => d.CategorySlug, o => o.MapFrom(s => s.Category != null ? s.Category.Slug : null))
                .ForMember(d => d.LocationName, o => o.MapFrom(s => s.CurrentLocation != null ? s.CurrentLocation.Name : null))
                .ForMember(d => d.LocationCity, o => o.MapFrom(s => s.CurrentLocation != null ? s.CurrentLocation.City : null))
                .ForMember(d => d.FeatureList, o => o.MapFrom(s => s.FeatureList))
                .ForMember(d => d.Visual, o => o.MapFrom(s => s))
                .ForMember(d => d.Reservation, o => o.Ignore())
                .ForMember(d => d.SimilarCars, o => o.Ignore());

            CreateMap<Car, CarFormViewModel>()
                .ForMember(d => d.Visual, o => o.MapFrom(s => s))
                .ForMember(d => d.Brands, o => o.Ignore())
                .ForMember(d => d.Categories, o => o.Ignore())
                .ForMember(d => d.Locations, o => o.Ignore());
            CreateMap<CarFormViewModel, Car>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.Plate, o => o.MapFrom(s => PlateHelper.Format(s.Plate)))
                .ForMember(d => d.Brand, o => o.Ignore())
                .ForMember(d => d.Category, o => o.Ignore())
                .ForMember(d => d.CurrentLocation, o => o.Ignore())
                .ForMember(d => d.Reservations, o => o.Ignore())
                .ForMember(d => d.CreatedAt, o => o.Ignore());

            CreateMap<Car, CarStatusViewModel>()
                .ForMember(d => d.BrandName, o => o.MapFrom(s => s.Brand != null ? s.Brand.Name : ""))
                .ForMember(d => d.CategoryName, o => o.MapFrom(s => s.Category != null ? s.Category.Name : ""))
                .ForMember(d => d.CategoryIcon, o => o.MapFrom(s => s.Category != null ? s.Category.Icon : null))
                .ForMember(d => d.LocationId, o => o.MapFrom(s => s.CurrentLocationId))
                .ForMember(d => d.LocationName, o => o.MapFrom(s => s.CurrentLocation != null ? s.CurrentLocation.Name : null))
                .ForMember(d => d.LocationCity, o => o.MapFrom(s => s.CurrentLocation != null ? s.CurrentLocation.City : null))
                .ForMember(d => d.LocationCode, o => o.MapFrom(s => s.CurrentLocation != null ? s.CurrentLocation.Code : null))
                .ForMember(d => d.LocationAddress, o => o.MapFrom(s => s.CurrentLocation != null ? s.CurrentLocation.Address : null))
                .ForMember(d => d.LocationPhone, o => o.MapFrom(s => s.CurrentLocation != null ? s.CurrentLocation.Phone : null))
                .ForMember(d => d.Visual, o => o.MapFrom(s => s))
                .ForMember(d => d.State, o => o.MapFrom(s => s.IsActive ? CarState.InOffice : CarState.Passive))
                .ForMember(d => d.ActiveRental, o => o.Ignore())
                .ForMember(d => d.NextReservation, o => o.Ignore())
                .ForMember(d => d.History, o => o.Ignore());

            CreateMap<FleetItem, CarStatusViewModel>()
                .IncludeMembers(s => s.Car)
                .ForMember(d => d.State, o => o.MapFrom(s => s.State))
                .ForMember(d => d.ActiveRental, o => o.MapFrom(s => s.ActiveRental))
                .ForMember(d => d.NextReservation, o => o.MapFrom(s => s.NextReservation))
                .ForMember(d => d.History, o => o.Ignore());

            CreateMap<Reservation, ReservationCardViewModel>()
                .ForMember(d => d.StatusText, o => o.MapFrom(s => s.Status.ToText()))
                .ForMember(d => d.StatusBadge, o => o.MapFrom(s => s.Status.ToBadge()))
                .ForMember(d => d.CarFullName, o => o.MapFrom(s => s.Car != null ? s.Car.FullName : ""))
                .ForMember(d => d.CarPlate, o => o.MapFrom(s => s.Car != null ? s.Car.Plate : ""))
                .ForMember(d => d.CarColor, o => o.MapFrom(s => s.Car != null ? s.Car.Color : ""))
                .ForMember(d => d.CarColorHex, o => o.MapFrom(s => s.Car != null ? s.Car.ColorHex : "#e5e7eb"))
                .ForMember(d => d.CarTransmission, o => o.MapFrom(s => s.Car != null ? s.Car.Transmission : ""))
                .ForMember(d => d.CarFuelType, o => o.MapFrom(s => s.Car != null ? s.Car.FuelType : ""))
                .ForMember(d => d.CarVisual, o => o.MapFrom(s => s.Car))
                .ForMember(d => d.PickupLocationName, o => o.MapFrom(s => s.PickupLocation != null ? s.PickupLocation.Name : ""))
                .ForMember(d => d.PickupLocationCity, o => o.MapFrom(s => s.PickupLocation != null ? s.PickupLocation.City : ""))
                .ForMember(d => d.ReturnLocationName, o => o.MapFrom(s => s.ReturnLocation != null ? s.ReturnLocation.Name : ""))
                .ForMember(d => d.ReturnLocationCity, o => o.MapFrom(s => s.ReturnLocation != null ? s.ReturnLocation.City : ""))
                .ForMember(d => d.UserFullName, o => o.MapFrom(s => s.User != null ? s.User.FullName : null))
                .ForMember(d => d.ShowCancel, o => o.Ignore());

            CreateMap<ReservationCreateViewModel, Reservation>()
                .ForMember(d => d.FullName, o => o.MapFrom(s => s.FullName.Trim()))
                .ForMember(d => d.Email, o => o.MapFrom(s => s.Email.Trim().ToLowerInvariant()))
                .ForMember(d => d.Phone, o => o.MapFrom(s => s.Phone.Trim()))
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.Code, o => o.Ignore())
                .ForMember(d => d.Car, o => o.Ignore())
                .ForMember(d => d.PickupLocation, o => o.Ignore())
                .ForMember(d => d.ReturnLocation, o => o.Ignore())
                .ForMember(d => d.User, o => o.Ignore())
                .ForMember(d => d.UserId, o => o.Ignore())
                .ForMember(d => d.TotalDays, o => o.Ignore())
                .ForMember(d => d.DailyPrice, o => o.Ignore())
                .ForMember(d => d.ExtrasTotal, o => o.Ignore())
                .ForMember(d => d.TotalPrice, o => o.Ignore())
                .ForMember(d => d.Status, o => o.Ignore())
                .ForMember(d => d.CreatedAt, o => o.Ignore());

            CreateMap<BlogPost, BlogCardViewModel>()
                .ForMember(d => d.Slug, o => o.MapFrom(s => s.Slug ?? ""))
                .ForMember(d => d.LikeCount, o => o.MapFrom(s => s.Likes.Count))
                .ForMember(d => d.CommentCount, o => o.MapFrom(s => s.Comments.Count(c => c.IsApproved)))
                .ForMember(d => d.ReadingMinutes, o => o.MapFrom(s => ReadingTime(s.Content)))
                .ForMember(d => d.Size, o => o.Ignore());

            CreateMap<BlogPost, BlogDetailViewModel>()
                .ForMember(d => d.Slug, o => o.MapFrom(s => s.Slug ?? ""))
                .ForMember(d => d.LikeCount, o => o.MapFrom(s => s.Likes.Count))
                .ForMember(d => d.CommentCount, o => o.MapFrom(s => s.Comments.Count(c => c.IsApproved)))
                .ForMember(d => d.ReadingMinutes, o => o.MapFrom(s => ReadingTime(s.Content)))
                .ForMember(d => d.Comments, o => o.Ignore())
                .ForMember(d => d.IsLiked, o => o.Ignore())
                .ForMember(d => d.IsAuthenticated, o => o.Ignore())
                .ForMember(d => d.ShareUrl, o => o.Ignore())
                .ForMember(d => d.NewComment, o => o.Ignore())
                .ForMember(d => d.Related, o => o.Ignore());

            CreateMap<BlogPost, BlogPostViewModel>();
            CreateMap<BlogPostViewModel, BlogPost>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.Slug, o => o.Ignore())
                .ForMember(d => d.CreatedAt, o => o.Ignore())
                .ForMember(d => d.ViewCount, o => o.Ignore())
                .ForMember(d => d.Comments, o => o.Ignore())
                .ForMember(d => d.Likes, o => o.Ignore());

            CreateMap<BlogComment, BlogCommentViewModel>()
                .ForMember(d => d.UserFullName, o => o.MapFrom(s => s.User != null ? s.User.FullName : "Üye"))
                .ForMember(d => d.PostTitle, o => o.MapFrom(s => s.BlogPost != null ? s.BlogPost.Title : ""))
                .ForMember(d => d.PostSlug, o => o.MapFrom(s => s.BlogPost != null ? s.BlogPost.Slug : ""))
                .ForMember(d => d.Replies, o => o.Ignore())
                .ForMember(d => d.CanDelete, o => o.Ignore())
                .ForMember(d => d.CanReply, o => o.Ignore());

            CreateMap<BlogCommentCreateViewModel, BlogComment>()
                .ForMember(d => d.Content, o => o.MapFrom(s => s.Content.Trim()))
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.UserId, o => o.Ignore())
                .ForMember(d => d.User, o => o.Ignore())
                .ForMember(d => d.BlogPost, o => o.Ignore())
                .ForMember(d => d.Parent, o => o.Ignore())
                .ForMember(d => d.Replies, o => o.Ignore())
                .ForMember(d => d.IsApproved, o => o.Ignore())
                .ForMember(d => d.CreatedAt, o => o.Ignore());

            CreateMap<ContactMessage, ContactViewModel>()
                .ForMember(d => d.Offices, o => o.Ignore());
            CreateMap<ContactViewModel, ContactMessage>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.IsRead, o => o.Ignore())
                .ForMember(d => d.CreatedAt, o => o.Ignore());

            CreateMap<RegisterViewModel, AppUser>()
                .ForMember(d => d.UserName, o => o.MapFrom(s => s.Email.Trim().ToLowerInvariant()))
                .ForMember(d => d.Email, o => o.MapFrom(s => s.Email.Trim().ToLowerInvariant()))
                .ForMember(d => d.PhoneNumber, o => o.MapFrom(s => s.Phone))
                .ForMember(d => d.FullName, o => o.MapFrom(s => s.FullName.Trim()))
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.CreatedAt, o => o.Ignore())
                .ForMember(d => d.IsActive, o => o.Ignore());

            CreateMap<AppUser, ProfileViewModel>()
                .ForMember(d => d.Email, o => o.MapFrom(s => s.Email ?? ""))
                .ForMember(d => d.Phone, o => o.MapFrom(s => s.PhoneNumber))
                .ForMember(d => d.ReservationCount, o => o.MapFrom(s => s.Reservations.Count))
                .ForMember(d => d.LikeCount, o => o.MapFrom(s => s.BlogLikes.Count))
                .ForMember(d => d.CommentCount, o => o.MapFrom(s => s.BlogComments.Count))
                .ForMember(d => d.Roles, o => o.Ignore());
            CreateMap<ProfileViewModel, AppUser>()
                .ForMember(d => d.FullName, o => o.MapFrom(s => s.FullName.Trim()))
                .ForMember(d => d.PhoneNumber, o => o.MapFrom(s => s.Phone))

                .ForMember(d => d.Email, o => o.Ignore())
                .ForMember(d => d.CreatedAt, o => o.Ignore());

            CreateMap<AppUser, UserRolesViewModel>()
                .ForMember(d => d.Email, o => o.MapFrom(s => s.Email ?? ""))
                .ForMember(d => d.Phone, o => o.MapFrom(s => s.PhoneNumber))
                .ForMember(d => d.ReservationCount, o => o.MapFrom(s => s.Reservations.Count))
                .ForMember(d => d.Roles, o => o.Ignore())
                .ForMember(d => d.SelectedRoles, o => o.Ignore())
                .ForMember(d => d.AllRoles, o => o.Ignore());

            CreateMap<AppRole, RoleViewModel>()
                .ForMember(d => d.Name, o => o.MapFrom(s => s.Name ?? ""))
                .ForMember(d => d.IsSystem, o => o.MapFrom(s => AppRoles.System.Contains(s.Name)))
                .ForMember(d => d.UserCount, o => o.Ignore())
                .ForMember(d => d.Selected, o => o.Ignore());
            CreateMap<RoleViewModel, AppRole>()
                .ForMember(d => d.Name, o => o.MapFrom(s => s.Name.Trim()))
                .ForMember(d => d.Description, o => o.MapFrom(s => s.Description))
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.CreatedAt, o => o.Ignore());

            CreateMap<CarListViewModel, CarSearchCriteria>()
                .ForMember(d => d.CategorySlug, o => o.MapFrom(s => s.CaravanMode ? "karavan" : null));
            CreateMap<AdminCarListViewModel, FleetCriteria>()
                .ForMember(d => d.City, o => o.Ignore());
            CreateMap<AdminReservationListViewModel, ReservationSearchCriteria>();
            CreateMap<AdminReportViewModel, ReportCriteria>();
            CreateMap<BlogListViewModel, BlogSearchCriteria>()
                .ForMember(d => d.PageSize, o => o.Ignore());
        }

        public static int ReadingTime(string? html)
        {
            if (string.IsNullOrWhiteSpace(html)) return 1;
            var text = System.Text.RegularExpressions.Regex.Replace(html, "<[^>]+>", " ");
            var words = text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Length;
            return Math.Max(1, (int)Math.Round(words / 200.0));
        }
    }
}
