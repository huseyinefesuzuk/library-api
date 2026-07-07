using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Security.Cryptography;

namespace Library_App
{
    public class LibraryService
    {
        private List<LibraryItem> _items;

        public LibraryService()
        {
            _items = new List<LibraryItem>();
        }

        public void AddItem(LibraryItem item)
        {
            _items.Add(item);
        }

        public List<LibraryItem> GetAllItems()
        {
            return _items;
        }

        public List<LibraryItem> GetItemSortedByTitle()
        {
            return _items.OrderBy(item => item.Title).ToList();
        }

        public List<LibraryItem> GetItemsOver300Pages()
        {
            return _items.Where(item => item.PageCount > 300).ToList();
        }

        public LibraryItem? FindByISBN(string isbn)
        {
            return _items.FirstOrDefault(item => item.ISBN == isbn); 
        }

        public List<string?> GetTitles()
        {
            return _items.Select(item => item.Title).ToList();
        }

        public Dictionary<string, List<LibraryItem>> GetItemsGroupedByType()
        {
            var grouped = new Dictionary<string, List<LibraryItem>>();

            grouped.Add("Kitap", new List<LibraryItem>());
            grouped.Add("Dergi", new List<LibraryItem>());

            foreach (var i in _items)
            {
                if (i is Book)
                {
                    grouped["Kitap"].Add(i);
                }
                else 
                {
                    grouped["Dergi"].Add(i);
                }
            }

            return grouped; 

        }
    }
}
