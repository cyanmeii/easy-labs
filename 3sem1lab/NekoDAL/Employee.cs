using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NekoDAL
{
    public class Employee : IDomainObject, IClient
    {
        public int ID { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Surname { get; set; } = string.Empty;
        public string SecondName { get; set; } = string.Empty;
        public double PayingPerShift {  get; set; }
        public double PaymentPerMonth { get; set; }
        public string Post { get; set; }
        //добавить изображение сотрудника - потом придумаю, как объект OLE из таблицы импортировать
        public string Specialty { get; set; } = string.Empty;
        public double Rating { get; set; }
        public string PhoneNumber { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string BankCard { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;

        //добавить дату рождения сотрудника в соответствующем типе - день, месяц, год
    }
}
