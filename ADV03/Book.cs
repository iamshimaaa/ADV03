using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADV03
{
    //User_Defined Delegate
    public delegate string BookFunction(Book book);

    // 1.Considering the Code Below, Write Down the Body of all
    //Listed Methods and Properties and Constructor:
    public class Book
    {
        private string iSPN;
        private string title;
        private string[] authors;
        private DateTime publicationDate;
        private decimal price;

        public string ISPN
        {
            get { return iSPN; }
            set { iSPN = value; }
        }

        public string Title
        {
            get { return title; }
            set { title = value; }
        }

        public string[] Authors
        {
            get { return authors; }
            set { authors = value; }
        }

        public DateTime PublicationDate
        {
            get { return publicationDate; }
            set { publicationDate = value; }
        }

        public decimal Price
        {
            get { return price; }
            set { price = value; }
        }

        public Book(string ispn, string title, string[] authors, DateTime publicationDate, decimal price)
        {
            ISPN = ispn;
            Title = title;
            Authors = authors;
            PublicationDate = publicationDate;
            Price = price;
        }

        public override string ToString()
        {
            return $"Title: {Title}, Authors: {string.Join(", ", Authors)}, Price: {Price:C}";
        }
    }

    
}
