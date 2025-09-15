using AutoMapper;
using ListWatch.DTOs;
using ListWatch.Models;

namespace ListWatch.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // --- THIS MAPPING IS NOW FIXED AND EXPLICIT ---
            CreateMap<MovieDto, Movie>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.TmdId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.ItemType, opt => opt.MapFrom(src => src.Type))
                .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Title))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
                .ForMember(dest => dest.PosterUrl, opt => opt.MapFrom(src => src.PosterUrl))
                .ForMember(dest => dest.TrailerUrl, opt => opt.MapFrom(src => src.TrailerUrl))
                .ForMember(dest => dest.ReleaseYear, opt => opt.MapFrom(src => src.ReleaseYear))
                .ForMember(dest => dest.Rating, opt => opt.MapFrom(src => src.Rating))
                .ForMember(dest => dest.TotalEpisodes, opt => opt.MapFrom(src => src.TotalEpisodes))
                .ForMember(dest => dest.Genres, opt => opt.MapFrom(src => string.Join(", ", src.Genres))); // Join the list into a string

            // This mapping from the DB to the response DTO remains the same
            CreateMap<WatchListItems, WatchListItemDto>()
                .ForMember(dest => dest.Genres, opt => opt.MapFrom(src => src.Movie.Genres)) // Add genres to the output DTO
                                                                                             // ... (rest of the mappings are the same)
                .ForMember(dest => dest.MovieId, opt => opt.MapFrom(src => src.Movie.Id))
                .ForMember(dest => dest.TmdId, opt => opt.MapFrom(src => src.Movie.TmdId))
                .ForMember(dest => dest.ItemType, opt => opt.MapFrom(src => src.Movie.ItemType))
                .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Movie.Title))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Movie.Description))
                .ForMember(dest => dest.PosterUrl, opt => opt.MapFrom(src => src.Movie.PosterUrl))
                .ForMember(dest => dest.TrailerUrl, opt => opt.MapFrom(src => src.Movie.TrailerUrl))
                .ForMember(dest => dest.ReleaseYear, opt => opt.MapFrom(src => src.Movie.ReleaseYear))
                .ForMember(dest => dest.Rating, opt => opt.MapFrom(src => src.Movie.Rating))
                .ForMember(dest => dest.TotalEpisodes, opt => opt.MapFrom(src => src.Movie.TotalEpisodes));
        }
    }
}