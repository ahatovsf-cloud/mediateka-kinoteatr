using MediatekaKinoteatr.Models;

namespace MediatekaKinoteatr.Services
{
    /// <summary>
    /// Демонстрационный каталог, который загружается в пустую базу при первом запуске.
    /// Названия постеров совпадают с файлами в Assets/Posters.
    /// </summary>
    public static class DemoCatalog
    {
        public static List<MediaItem> Create()
        {
            var list = new List<MediaItem>
            {
                Film("inception", "Начало", "Inception", 2010, "Фантастика, боевик", "Кристофер Нолан",
                    "Леонардо ДиКаприо, Джозеф Гордон-Левитт", 148, 10, WatchStatus.Watched,
                    "Вор, крадущий идеи из сновидений, получает заказ на внедрение мысли в чужой разум.", true),

                Film("interstellar", "Интерстеллар", "Interstellar", 2014, "Фантастика, драма", "Кристофер Нолан",
                    "Мэттью Макконахи, Энн Хэтэуэй", 169, 9, WatchStatus.Watched,
                    "Команда исследователей ищет новый дом для человечества среди звёзд.", true),

                Film("matrix", "Матрица", "The Matrix", 1999, "Фантастика, боевик", "Братья Вачовски",
                    "Киану Ривз, Лоренс Фишбёрн", 136, 10, WatchStatus.Watched,
                    "Хакер узнаёт, что окружающий мир — симуляция, управляемая машинами.", true),

                Film("pulp_fiction", "Криминальное чтиво", "Pulp Fiction", 1994, "Криминал, драма", "Квентин Тарантино",
                    "Джон Траволта, Сэмюэл Л. Джексон", 154, 9, WatchStatus.Watched,
                    "Несколько пересекающихся криминальных историй Лос-Анджелеса.", true),

                Film("fight_club", "Бойцовский клуб", "Fight Club", 1999, "Драма, триллер", "Дэвид Финчер",
                    "Брэд Питт, Эдвард Нортон", 139, 9, WatchStatus.Watched,
                    "Офисный клерк и торговец мылом создают подпольный клуб.", true),

                Film("forrest_gump", "Форрест Гамп", "Forrest Gump", 1994, "Драма, комедия", "Роберт Земекис",
                    "Том Хэнкс, Робин Райт", 142, 9, WatchStatus.Watched,
                    "Жизнь наивного и доброго человека на фоне истории США.", false),

                Film("shawshank", "Побег из Шоушенка", "The Shawshank Redemption", 1994, "Драма", "Фрэнк Дарабонт",
                    "Тим Роббинс, Морган Фриман", 142, 10, WatchStatus.Watched,
                    "Банкир отбывает пожизненный срок за преступление, которого не совершал.", true),

                Film("dark_knight", "Тёмный рыцарь", "The Dark Knight", 2008, "Боевик, триллер", "Кристофер Нолан",
                    "Кристиан Бэйл, Хит Леджер", 152, 10, WatchStatus.Watched,
                    "Бэтмен сталкивается с Джокером — хаотичным мастером преступлений.", true),

                Film("godfather", "Крёстный отец", "The Godfather", 1972, "Криминал, драма", "Фрэнсис Форд Коппола",
                    "Марлон Брандо, Аль Пачино", 175, 10, WatchStatus.Watched,
                    "История могущественной мафиозной семьи Корлеоне.", true),

                Film("lord_of_the_rings", "Властелин колец: Братство кольца", "The Lord of the Rings: The Fellowship of the Ring",
                    2001, "Фэнтези, приключения", "Питер Джексон", "Элайджа Вуд, Иэн Маккеллен", 178, 10, WatchStatus.Watched,
                    "Хоббит Фродо должен уничтожить Кольцо Всевластия.", true),

                Film("green_mile", "Зелёная миля", "The Green Mile", 1999, "Драма, мистика", "Фрэнк Дарабонт",
                    "Том Хэнкс, Майкл Кларк Дункан", 189, 9, WatchStatus.Watched,
                    "Надзиратель блока смертников встречает заключённого с даром исцеления.", false),

                Film("parasite", "Паразиты", "Parasite", 2019, "Драма, триллер", "Пон Джун-хо",
                    "Сон Кан-хо, Ли Сон-гюн", 132, 9, WatchStatus.Watched,
                    "Бедная семья постепенно проникает в дом богатых людей.", false),

                Film("drive", "Драйв", "Drive", 2011, "Боевик, драма", "Николас Виндинг Рефн",
                    "Райан Гослинг, Кэри Маллиган", 100, 8, WatchStatus.Watched,
                    "Каскадёр по ночам работает водителем для грабителей.", false),

                Film("whiplash", "Одержимость", "Whiplash", 2014, "Драма, музыка", "Дэмьен Шазелл",
                    "Майлз Теллер, Дж. К. Симмонс", 107, 9, WatchStatus.Watched,
                    "Молодой барабанщик попадает к безжалостному преподавателю консерватории.", false),

                Film("grand_budapest", "Отель «Гранд Будапешт»", "The Grand Budapest Hotel", 2014, "Комедия, приключения",
                    "Уэс Андерсон", "Рэйф Файнс, Тони Револори", 99, 8, WatchStatus.Watched,
                    "Консьерж и лобби-бой втянуты в историю о украденной картине.", false),

                Film("django", "Джанго освобождённый", "Django Unchained", 2012, "Вестерн, драма", "Квентин Тарантино",
                    "Джейми Фокс, Кристоф Вальц", 165, 8, WatchStatus.Watched,
                    "Освобождённый раб ищет жену и мстит плантаторам.", false),

                Film("gladiator", "Гладиатор", "Gladiator", 2000, "Боевик, драма", "Ридли Скотт",
                    "Рассел Кроу, Хоакин Феникс", 155, 9, WatchStatus.Watched,
                    "Римский генерал становится гладиатором, чтобы отомстить.", false),

                Film("seven", "Семь", "Seven", 1995, "Триллер, криминал", "Дэвид Финчер",
                    "Брэд Питт, Морган Фриман", 127, 9, WatchStatus.Watched,
                    "Два детектива расследуют серию убийств по семи смертным грехам.", false),

                Film("titanic", "Титаник", "Titanic", 1997, "Драма, мелодрама", "Джеймс Кэмерон",
                    "Леонардо ДиКаприо, Кейт Уинслет", 194, 8, WatchStatus.Watched,
                    "История любви на борту тонущего лайнера.", false),

                Film("avatar", "Аватар", "Avatar", 2009, "Фантастика, приключения", "Джеймс Кэмерон",
                    "Сэм Уортингтон, Зои Салдана", 162, 8, WatchStatus.Watched,
                    "Морпех попадает на Пандору и влюбляется в местную принцессу.", false),

                Film("back_to_future", "Назад в будущее", "Back to the Future", 1985, "Фантастика, комедия",
                    "Роберт Земекис", "Майкл Дж. Фокс, Кристофер Ллойд", 116, 9, WatchStatus.Watched,
                    "Подросток на машине времени попадает в 1955 год к своим юным родителям.", false),

                Film("alien", "Чужой", "Alien", 1979, "Ужасы, фантастика", "Ридли Скотт",
                    "Сигурни Уивер, Том Скерритт", 117, 8, WatchStatus.Watched,
                    "Экипаж грузового корабля встречает агрессивную инопланетную форму жизни.", false),

                Film("blade_runner", "Бегущий по лезвию", "Blade Runner", 1982, "Фантастика, неонуар", "Ридли Скотт",
                    "Харрисон Форд, Шон Янг", 117, 8, WatchStatus.Watched,
                    "Детектив охотится на андроидов, сбежавших на Землю.", false),

                Film("breaking_bad_film", "Путь: Во все тяжкие", "El Camino", 2019, "Криминал, драма", "Винс Гиллиган",
                    "Аарон Пол, Джесси Племонс", 122, 7, WatchStatus.Watched,
                    "Джесси Пинкман пытается уйти от прошлого после событий сериала.", false),

                Film("amelie", "Амели", "Amélie", 2001, "Комедия, мелодрама", "Жан-Пьер Жёне",
                    "Одри Тоту, Матьё Кассовиц", 122, 9, WatchStatus.Watched,
                    "Девушка из Монмартра тайно меняет жизни людей к лучшему.", false),

                Film("lion_king", "Король Лев", "The Lion King", 1994, "Анимация, приключения", "Роджер Аллерс",
                    "Мэттью Бродерик, Джереми Айронс", 88, 9, WatchStatus.Watched,
                    "Львёнок Симба должен вернуть себе трон.", false),

                Film("silence_lambs", "Молчание ягнят", "The Silence of the Lambs", 1991, "Триллер, криминал",
                    "Джонатан Демми", "Джоди Фостер, Энтони Хопкинс", 118, 9, WatchStatus.Watched,
                    "Стажёр ФБР ищет убийцу, советуясь с Ганнибалом Лектером.", false),

                Film("joker", "Джокер", "Joker", 2019, "Драма, триллер", "Тодд Филлипс",
                    "Хоакин Феникс, Роберт Де Ниро", 122, 8, WatchStatus.Watched,
                    "Неудавшийся комик постепенно превращается в Джокера.", false),

                Film("oppenheimer", "Оппенгеймер", "Oppenheimer", 2023, "Биография, драма", "Кристофер Нолан",
                    "Киллиан Мёрфи, Эмили Блант", 180, 9, WatchStatus.Watched,
                    "История создателя атомной бомбы и последствий его открытия.", false),

                Film("mad_max", "Безумный Макс: Дорога ярости", "Mad Max: Fury Road", 2015, "Боевик, фантастика",
                    "Джордж Миллер", "Том Харди, Шарлиз Терон", 120, 8, WatchStatus.Watched,
                    "Погоня через пустоши за свободу для группы беглецов.", false),

                Film("la_la_land", "Ла-Ла Ленд", "La La Land", 2016, "Мюзикл, мелодрама", "Дэмьен Шазелл",
                    "Райан Гослинг, Эмма Стоун", 128, 8, WatchStatus.Watched,
                    "Джазовый пианист и актриса ищут успех и теряют друг друга.", false),

                Film("green_book", "Зелёная книга", "Green Book", 2018, "Драма, комедия", "Питер Фаррелли",
                    "Вигго Мортенсен, Махершала Али", 130, 8, WatchStatus.Watched,
                    "Водитель-итальянец сопровождает пианиста-афроамериканца на гастролях по Югу.", false),

                Film("memento", "Помни", "Memento", 2000, "Триллер, детектив", "Кристофер Нолан",
                    "Гай Пирс, Кэрри-Энн Мосс", 113, 8, WatchStatus.Watched,
                    "Человек с потерей краткосрочной памяти расследует убийство жены.", false),

                Film("get_out", "Прочь", "Get Out", 2017, "Ужасы, триллер", "Джордан Пил",
                    "Дэниел Калуя, Эллисон Уильямс", 104, 8, WatchStatus.Watched,
                    "Поездка к родителям возлюбленной оборачивается кошмаром.", false),

                Film("baby_driver", "Малыш на драйве", "Baby Driver", 2017, "Боевик, криминал", "Эдгар Райт",
                    "Энсел Элгорт, Джон Хэмм", 113, 7, WatchStatus.WantToWatch,
                    "Молодой водитель мечтает уйти из криминала после последнего дела.", false),

                Series("breaking_bad", "Во все тяжкие", "Breaking Bad", 2008, "Криминал, драма", "Винс Гиллиган",
                    "Брайан Крэнстон, Аарон Пол", 49, 10, WatchStatus.Watched, 5,
                    "Учитель химии в безнадёжном положении начинает производить наркотики.", true),

                Series("better_call_saul", "Лучше звоните Солу", "Better Call Saul", 2015, "Криминал, драма", "Винс Гиллиган",
                    "Боб Оденкёрк, Джонатан Бэнкс", 46, 9, WatchStatus.Watching, 3,
                    "Приквел истории адвоката Джимми Макгилла.", false),

                Series("chernobyl", "Чернобыль", "Chernobyl", 2019, "Драма, история", "Крейг Мазин",
                    "Джаред Харрис, Стеллан Скарсгард", 65, 10, WatchStatus.Watched, 1,
                    "Реконструкция аварии на Чернобыльской АЭС и её последствий.", true),

                Series("stranger_things", "Очень странные дела", "Stranger Things", 2016, "Фантастика, ужасы",
                    "Братья Даффер", "Милли Бобби Браун, Дэвид Харбор", 51, 8, WatchStatus.Watching, 5,
                    "Дети из Хокинса сталкиваются с параллельным измерением.", false),

                Series("the_witcher", "Ведьмак", "The Witcher", 2019, "Фэнтези, приключения", "Лоурен Шмидт Хиссрич",
                    "Генри Кавилл, Аня Чалотра", 60, 7, WatchStatus.WantToWatch, 3,
                    "Ведьмак Геральт из Ривии странствует по миру, полному чудовищ.", false),

                Series("sherlock", "Шерлок", "Sherlock", 2010, "Детектив, драма", "Пол МакГиган",
                    "Бенедикт Камбербэтч, Мартин Фриман", 88, 9, WatchStatus.Watched, 4,
                    "Современная версия приключений Шерлока Холмса в Лондоне.", false),

                Series("house_of_dragon", "Дом Дракона", "House of the Dragon", 2022, "Фэнтези, драма", "Райан Кондал",
                    "Пэдди Консидайн, Эмили Кэри", 58, 8, WatchStatus.Watching, 2,
                    "История дома Таргариенов за 200 лет до «Игры престолов».", false),

                Series("squid_game", "Игра в кальмара", "Squid Game", 2021, "Триллер, драма", "Хван Дон-хёк",
                    "Ли Джон-джэ, Пак Хэ-су", 60, 8, WatchStatus.Watched, 2,
                    "Отчаявшиеся люди участвуют в смертельных детских играх.", false),

                Series("andor", "Андор", "Andor", 2022, "Фантастика, драма", "Тони Гилрой",
                    "Диего Луна, Стеллан Скарсгард", 45, 9, WatchStatus.Watching, 2,
                    "Вор Кассиан Андор становится частью повстанческого движения.", false),

                Series("fallout", "Фаллаут", "Fallout", 2024, "Фантастика, приключения", "Джонатан Нолан",
                    "Элла Пернелл, Уолтон Гоггинс", 55, 8, WatchStatus.Watching, 1,
                    "Жительницу убежища выбрасывает в пустоши постъядерной Америки.", false),

                Series("the_boys", "Пацаны", "The Boys", 2019, "Боевик, сатира", "Эрик Крипке",
                    "Карл Урбан, Энтони Старр", 60, 8, WatchStatus.WantToWatch, 1,
                    "Домашняя запись без своего постера — на плитке показывается заглушка.", false),
            };

            return list;
        }

        private static MediaItem Film(string poster, string title, string original, int year, string genre,
            string director, string cast, int duration, int rating, WatchStatus status, string description, bool favorite)
        {
            return new MediaItem
            {
                Kind = MediaKind.Film,
                PosterFile = poster + ".jpg",
                Title = title,
                OriginalTitle = original,
                Year = year,
                Genre = genre,
                Director = director,
                Cast = cast,
                Duration = duration,
                Rating = rating,
                Status = status,
                Description = description,
                IsFavorite = favorite
            };
        }

        private static MediaItem Series(string poster, string title, string original, int year, string genre,
            string director, string cast, int duration, int rating, WatchStatus status, int seasons,
            string description, bool favorite)
        {
            var item = new MediaItem
            {
                Kind = MediaKind.Series,
                PosterFile = poster + ".jpg",
                Title = title,
                OriginalTitle = original,
                Year = year,
                Genre = genre,
                Director = director,
                Cast = cast,
                Duration = duration,
                Rating = rating,
                Status = status,
                Description = description,
                IsFavorite = favorite
            };

            for (var s = 1; s <= seasons; s++)
            {
                var season = new Season { SeasonNumber = s };
                var episodeCount = 8 + (s % 3);
                for (var e = 1; e <= episodeCount; e++)
                {
                    season.Episodes.Add(new Episode
                    {
                        EpisodeNumber = e,
                        Title = $"Серия {e}",
                        // Первые сезоны просмотрены полностью, последний — частично.
                        IsWatched = s < seasons || (s == seasons && e <= episodeCount / 2)
                    });
                }
                item.Seasons.Add(season);
            }

            return item;
        }
    }
}
