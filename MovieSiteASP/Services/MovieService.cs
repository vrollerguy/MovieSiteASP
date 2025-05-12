using System.Collections.Generic;
using MovieSiteASP.Models;

namespace MovieSiteASP.Services
{
    public class MovieService
    {
        private readonly List<Movie> _movies;
        private const int MoviesPerPage = 6;

        public MovieService()
        {
            _movies = new List<Movie>
            {
                new Movie
                {
                    Id = 1,
                    Title = "Матрица",
                    Description = "Фильм о виртуальной реальности и человеческом сознании",
                    Director = "Вачовски",
                    Year = 1999,
                    Genre = "Фантастика",
                    ImageUrl = "/images/The Matrix 1999 - Etsy.jpg",
                    Rating = 8.7
                },
                new Movie
                {
                    Id = 2,
                    Title = "Начало",
                    Description = "Фильм о проникновении в подсознание человека",
                    Director = "Кристофер Нолан",
                    Year = 2010,
                    Genre = "Фантастика",
                    ImageUrl = "/images/Inception.jpg",
                    Rating = 8.8
                },
                new Movie
                {
                    Id = 3,
                    Title = "Риддик",
                    Description = "История о выживании в опасном мире",
                    Director = "Дэвид Туи",
                    Year = 2013,
                    Genre = "Фантастика",
                    ImageUrl = "/images/Riddick.jpg",
                    Rating = 6.8
                },
                new Movie
                {
                    Id = 4,
                    Title = "Бегущий по лезвию 2049",
                    Description = "Продолжение культового фильма о будущем человечества",
                    Director = "Дени Вильнёв",
                    Year = 2017,
                    Genre = "Фантастика",
                    ImageUrl = "/images/Blade Runner 2049.jpg",
                    Rating = 8.0
                },
                new Movie
                {
                    Id = 5,
                    Title = "Миссия невыполнима: Протокол Фантом",
                    Description = "Новые приключения агента Итэна Ханта",
                    Director = "Брэд Бёрд",
                    Year = 2011,
                    Genre = "Боевик",
                    ImageUrl = "/images/Ghost_Protocol.jpg",
                    Rating = 7.4
                },
                new Movie
                {
                    Id = 6,
                    Title = "Наутилус",
                    Description = "Приключения капитана Немо",
                    Director = "Майкл Андерсон",
                    Year = 1954,
                    Genre = "Приключения",
                    ImageUrl = "/images/Nautilus.jpg",
                    Rating = 7.0
                },
                new Movie
                {
                    Id = 7,
                    Title = "Kingsman: Секретная служба",
                    Description = "История о тайной организации супершпионов",
                    Director = "Мэттью Вон",
                    Year = 2014,
                    Genre = "Боевик",
                    ImageUrl = "/images/Kings_Man.jpg",
                    Rating = 7.7
                },
                new Movie
                {
                    Id = 8,
                    Title = "The Outfit",
                    Description = "Криминальная драма о портном и мафии",
                    Director = "Грэм Мур",
                    Year = 2022,
                    Genre = "Криминал",
                    ImageUrl = "/images/theoutfit.jpg",
                    Rating = 7.2
                },
                new Movie
                {
                    Id = 9,
                    Title = "Отряд самоубийц",
                    Description = "История о команде суперзлодеев",
                    Director = "Джеймс Ганн",
                    Year = 2021,
                    Genre = "Боевик",
                    ImageUrl = "/images/The  Suicide Squad.jpg",
                    Rating = 7.2
                },
                new Movie
                {
                    Id = 10,
                    Title = "Стражи Галактики",
                    Description = "Приключения команды космических героев",
                    Director = "Джеймс Ганн",
                    Year = 2014,
                    Genre = "Фантастика",
                    ImageUrl = "/images/Guardians of The Galaxy (2014).jpg",
                    Rating = 8.0
                },
                new Movie
                {
                    Id = 11,
                    Title = "Криминальное чтиво",
                    Description = "История о нескольких переплетающихся криминальных историях",
                    Director = "Квентин Тарантино",
                    Year = 1994,
                    Genre = "Криминал",
                    ImageUrl = "/images/Pulp_Fiction.jpg",
                    Rating = 8.9
                },
                new Movie
                {
                    Id = 12,
                    Title = "Оппенгеймер",
                    Description = "История создания атомной бомбы",
                    Director = "Кристофер Нолан",
                    Year = 2023,
                    Genre = "Драма",
                    ImageUrl = "/images/Oppenheimer.jpg",
                    Rating = 8.4
                },
                new Movie
                {
                    Id = 13,
                    Title = "Омерзительная восьмерка",
                    Description = "Вестерн о группе незнакомцев, застрявших в горной хижине",
                    Director = "Квентин Тарантино",
                    Year = 2015,
                    Genre = "Вестерн",
                    ImageUrl = "/images/The Hateful Eight.jpg",
                    Rating = 7.8
                },
                new Movie
                {
                    Id = 14,
                    Title = "Старикам тут не место",
                    Description = "Триллер о последствиях найденного чемодана с деньгами",
                    Director = "Братья Коэн",
                    Year = 2007,
                    Genre = "Триллер",
                    ImageUrl = "/images/NO COUNTRY FOR OLD MEN (2007).jpg",
                    Rating = 8.1
                },
                new Movie
                {
                    Id = 15,
                    Title = "Джон Уик 3",
                    Description = "Продолжение истории о легендарном киллере",
                    Director = "Чад Стахелски",
                    Year = 2019,
                    Genre = "Боевик",
                    ImageUrl = "/images/John_Wick_3.jpg",
                    Rating = 7.4
                },
                new Movie
                {
                    Id = 16,
                    Title = "Рокки",
                    Description = "История о боксере, получившем шанс на чемпионский титул",
                    Director = "Джон Эвилдсен",
                    Year = 1976,
                    Genre = "Драма",
                    ImageUrl = "/images/Rocky (1976).jpg",
                    Rating = 8.1
                },
                new Movie
                {
                    Id = 17,
                    Title = "Таксист",
                    Description = "История о ветеране вьетнамской войны, работающем таксистом",
                    Director = "Мартин Скорсезе",
                    Year = 1976,
                    Genre = "Драма",
                    ImageUrl = "/images/Taxi_Driver.jpg",
                    Rating = 8.2
                },
                new Movie
                {
                    Id = 18,
                    Title = "Шоу Трумана",
                    Description = "История о человеке, чья жизнь оказалась телешоу",
                    Director = "Питер Уир",
                    Year = 1998,
                    Genre = "Драма",
                    ImageUrl = "/images/The_Truman_show.jpg",
                    Rating = 8.2
                },
                new Movie
                {
                    Id = 19,
                    Title = "Игра в кальмара 2",
                    Description = "Продолжение популярного сериала о смертельных играх",
                    Director = "Хван Дон Хёк",
                    Year = 2024,
                    Genre = "Триллер",
                    ImageUrl = "/images/Squid_Game_2.jpg",
                    Rating = 7.5
                },
                new Movie
                {
                    Id = 20,
                    Title = "Джокер",
                    Description = "История происхождения одного из самых известных злодеев",
                    Director = "Тодд Филлипс",
                    Year = 2019,
                    Genre = "Триллер",
                    ImageUrl = "/images/Joker.jpg",
                    Rating = 8.4
                },
                new Movie
                {
                    Id = 21,
                    Title = "Бойцовский клуб",
                    Description = "История о подпольном бойцовском клубе и его создателе",
                    Director = "Дэвид Финчер",
                    Year = 1999,
                    Genre = "Драма",
                    ImageUrl = "/images/fight_club.jpg",
                    Rating = 8.8
                },
                new Movie
                {
                    Id = 22,
                    Title = "Крестный отец",
                    Description = "Эпическая история о сицилийской мафиозной семье",
                    Director = "Фрэнсис Форд Коппола",
                    Year = 1972,
                    Genre = "Криминал",
                    ImageUrl = "/images/The_Godfather.jpg",
                    Rating = 9.2
                },
                new Movie
                {
                    Id = 23,
                    Title = "Годзилла и Конг: Новая империя",
                    Description = "Новое противостояние легендарных монстров",
                    Director = "Адам Уингард",
                    Year = 2024,
                    Genre = "Фантастика",
                    ImageUrl = "/images/Godzilla x Kong_ The New Empire 2024.jpg",
                    Rating = 7.0
                },
                new Movie
                {
                    Id = 24,
                    Title = "Адвокат дьявола",
                    Description = "История о молодом адвокате и его необычном боссе",
                    Director = "Тейлор Хэкфорд",
                    Year = 1997,
                    Genre = "Триллер",
                    ImageUrl = "/images/Адвокат дьявола 1997.jpg",
                    Rating = 7.5
                },
                new Movie
                {
                    Id = 25,
                    Title = "Терминатор 2: Судный день",
                    Description = "Продолжение истории о противостоянии человека и машины",
                    Director = "Джеймс Кэмерон",
                    Year = 1991,
                    Genre = "Фантастика",
                    ImageUrl = "/images/Terminator_2.jpg",
                    Rating = 8.6
                }
            };
        }

        public (IEnumerable<Movie> Movies, int TotalPages) GetMovies(int page)
        {
            var totalPages = (int)Math.Ceiling(_movies.Count / (double)MoviesPerPage);
            var movies = _movies
                .Skip((page - 1) * MoviesPerPage)
                .Take(MoviesPerPage);
            
            return (movies, totalPages);
        }

        public Movie GetMovieById(int id)
        {
            return _movies.Find(m => m.Id == id);
        }
    }
} 