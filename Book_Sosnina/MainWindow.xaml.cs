using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Xml.Linq;



namespace Book_Sosnina
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public List<Classes.Author> AllAuthors = Classes.Author.AllAuthors();
        public List<Classes.Genre> AllGenres = Classes.Genre.AllGenres();
        public List<Classes.Book> AllBooks = Classes.Book.AllBook();


        private const string Path = @"E:\3 курс\МДК 01.01 Ощепков\books.txt";


        public MainWindow()
        {
            InitializeComponent();

            AddAuthors();
            AddGenres();
            AddYear();
            CreateUI(AllBooks);
        }

        public void AddAuthors()
        {
            cbAuthors.Items.Add("Выберите ...");
            foreach (Classes.Author Author in AllAuthors)
                cbAuthors.Items.Add(Author.FIO);
        }

        public void AddGenres()
        {
            cbGenres.Items.Add("Выберите ...");
            foreach (Classes.Genre Genre in AllGenres)
                cbGenres.Items.Add(Genre.Name);
        }

        public void AddYear()
        {
            cbYear.Items.Add("Выберите ...");
            List<int> AllYears = new List<int>();
            foreach(Classes.Book Book in AllBooks)
            {
                if(AllYears.Find(x => x == Book.Year) == 0)
                {
                    cbYear.Items.Add(Book.Year.ToString());
                    AllYears.Add(Book.Year);
                }
            }
        }
        
        public void CreateUI(List<Classes.Book> AllBooks)
        {
            parent.Children.Clear();
            foreach (Classes.Book Book in AllBooks)
                parent.Children.Add(new Elements.Element(Book));
        }

        public void Search()
        {
            List<Classes.Book> FindBook = AllBooks.FindAll(x => x.Name.ToLower().Contains(tbSearch.Text.ToLower()));

            if(cbAuthors.SelectedIndex > 0)
            {
                Classes.Author SelectAuthors = AllAuthors.Find(x => x.FIO == cbAuthors.SelectedItem.ToString());
                FindBook = FindBook.FindAll(
                    x => x.Authors.Find(
                        y => y.Id == SelectAuthors.Id) != null);
            }

            if (cbGenres.SelectedIndex > 0)
            {
                Classes.Genre SelectGenres = AllGenres.Find(x => x.Name == cbGenres.SelectedItem.ToString());
                FindBook = FindBook.FindAll(
                    x => x.Genres.Find(
                        y => y.Id == SelectGenres.Id) != null);
            }

            if (cbYear.SelectedIndex > 0)
            {
                FindBook = FindBook.FindAll(x => x.Year == int.Parse(cbYear.SelectedItem.ToString()));
            }

            CreateUI(FindBook);
        }

        private void Search_Book(object sender, KeyEventArgs e) => Search();

        private void SelectAuthors(object sender, SelectionChangedEventArgs e) => Search();

        private void Save(object sender, RoutedEventArgs e)
        {
            StreamWriter sw = new StreamWriter(Path, true, Encoding.UTF8);
            foreach (Classes.Book Book in AllBooks)
            {
                string genreNames = "";
                for (int i = 0; i < Book.Genres.Count; i++)
                {
                    genreNames += Book.Genres[i].Name;
                    if (i < Book.Genres.Count - 1)
                        genreNames += ",";
                }

                string authorNames = "";
                for (int i = 0; i < Book.Authors.Count; i++)
                {
                    authorNames += Book.Authors[i].FIO;
                    if (i < Book.Authors.Count - 1)
                        authorNames += ",";
                }

                sw.WriteLine(Book.Id + "|" + Book.Name + "|" + genreNames + "|" + authorNames + "|" + Book.Year);
            }

            sw.Close();
            MessageBox.Show("Данные сохранены");

        }

        private void Open(object sender, RoutedEventArgs e)
        {
            if (!File.Exists(Path))
            {
                MessageBox.Show("Файл не найден");
                return;
            }
            List<Classes.Book> loadedBooks = new List<Classes.Book>();
            StreamReader sr = new StreamReader(Path, Encoding.UTF8);

            while (!sr.EndOfStream)
            {
                string line = sr.ReadLine();

                if (line.Trim() == "")
                    continue;

                string[] p = line.Split('|');

                if (p.Length != 5)
                    continue;

                int id = int.Parse(p[0]);
                string name = p[1];
                string genreNamesStr = p[2];
                string authorNamesStr = p[3];
                int year = int.Parse(p[4]);

                List<Classes.Genre> bookGenres = new List<Classes.Genre>();
                if (genreNamesStr != "")
                {
                    string[] gNames = genreNamesStr.Split(',');
                    for (int i = 0; i < gNames.Length; i++)
                    {
                        string gname = gNames[i].Trim();
                        Classes.Genre found = AllGenres.Find(x => x.Name == gname);
                        //если нет
                        if (found == null)
                        {
                            // присваиваем айди
                            int maxId = 0;
                            for (int j = 0; j < AllGenres.Count; j++)
                            {
                                if (AllGenres[j].Id > maxId)
                                    maxId = AllGenres[j].Id;
                            }

                            found = new Classes.Genre(maxId + 1, gname);
                            AllGenres.Add(found);
                        }

                        bookGenres.Add(found);
                    }
                }

                List<Classes.Author> bookAuthors = new List<Classes.Author>();
                if (authorNamesStr != "")
                {
                    string[] aNames = authorNamesStr.Split(',');
                    for (int i = 0; i < aNames.Length; i++)
                    {
                        string aname = aNames[i].Trim();
                        Classes.Author found = AllAuthors.Find(x => x.FIO == aname);
                        //если нет
                        if (found == null)
                        {
                            // присваиваем айди
                            int maxId = 0;
                            for (int j = 0; j < AllAuthors.Count; j++)
                            {
                                if (AllAuthors[j].Id > maxId)
                                    maxId = AllAuthors[j].Id;
                            }

                            found = new Classes.Author(maxId + 1, aname);
                            AllAuthors.Add(found);
                        }

                        bookAuthors.Add(found);
                    }
                }

                loadedBooks.Add(new Classes.Book(id, name, bookGenres, bookAuthors, year));
            }

            sr.Close();

            AllBooks = loadedBooks;

            //обнов выпад списки
            cbAuthors.Items.Clear();
            cbGenres.Items.Clear();
            cbYear.Items.Clear();
            AddAuthors();
            AddGenres();
            AddYear();

            CreateUI(AllBooks);

            MessageBox.Show("Данные загружены из файла");

        }
    }
}
