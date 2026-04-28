namespace _8._2.SP
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    class Actor
    {
        public string Name;
        public string Role;
    }

    class Film
    {
        public string Title;
        public string Genre;
        public string Director;
        public int Year;
        public int Duration;
        public string Studio;
        public List<Actor> Actors = new();
    }

    class Template
    {
        public string FilmFull(Film film) =>
    $@"Title: {film.Title}
Genre: {film.Genre}
Director: {film.Director}
Year: {film.Year}
Duration: {film.Duration} min
Studio: {film.Studio}

||| Actors |||
{string.Join("\n", film.Actors.Select(a => $"{a.Name} - {a.Role}"))}";

        public string FilmShort(Film film) =>
            $"{film.Title} ({film.Year}) - {film.Genre}";

        public string ActorFull(Actor actor) =>
            $"Actor: {actor.Name}\nRole: {actor.Role}";
    }

    class FilmView
    {
        private Template template = new Template();

        public void ShowFullFilm(Film film)
        {
            Console.WriteLine(template.FilmFull(film));
        }

        public void ShowShortFilm(Film film)
        {
            Console.WriteLine(template.FilmShort(film));
        }

        public void ShowActor(Actor actor)
        {
            Console.WriteLine(template.ActorFull(actor));
        }
    }

    class FilmController
    {
        private Film film;
        private FilmView view;

        public FilmController(Film film, FilmView view)
        {
            this.film = film;
            this.view = view;
        }

        public void ShowFullFilm()
        {
            view.ShowFullFilm(film);
        }

        public void ShowShortFilm()
        {
            view.ShowShortFilm(film);
        }

        public void ShowActors()
        {
            foreach (var actor in film.Actors)
                view.ShowActor(actor);
        }
    }

    class Program
    {
        static void Main()
        {
            var film = new Film
            {
                Title = "Inception",
                Genre = "Sci-Fi",
                Director = "Christopher Nolan",
                Year = 2010,
                Duration = 148,
                Studio = "Warner Bros",
                Actors = new List<Actor>
            {
                new Actor { Name = "Leonardo DiCaprio", Role = "Cobb" },
                new Actor { Name = "Joseph Gordon-Levitt", Role = "Arthur" }
            }
            };

            var view = new FilmView();
            var controller = new FilmController(film, view);

            Console.WriteLine("||| SHORT |||");
            controller.ShowShortFilm();

            Console.WriteLine("\n||| FULL |||");
            controller.ShowFullFilm();

            Console.WriteLine("\n||| ACTORS |||");
            controller.ShowActors();
        }
    }
}
