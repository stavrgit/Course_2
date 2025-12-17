using Course_2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Course_2.Tables
{
    public static class HeaderLocalizer
    {
        private static readonly Dictionary<(Type, string), string> _russianHeaders = new()
{
    { (typeof(Order), "Id"), "ID" },
    { (typeof(Order), "IdClient"), "Клиент" },
    { (typeof(Order), "IdWorker"), "Мастер" },
    { (typeof(Order), "RepairCost"), "Стоимость ремонта" },
    { (typeof(Order), "HireDate"), "Дата приёма" },
    { (typeof(Order), "IssueDate"), "Дата выдачи" },
    { (typeof(Order), "RepairDuration"), "Срок ремонта" },

    { (typeof(City), "Id"), "ID" },
    { (typeof(City), "Name"), "Название города" },

    { (typeof(Bank), "Id"), "ID" },
    { (typeof(Bank), "Name"), "Название банка" },

    { (typeof(Brand), "Id"), "ID" },
    { (typeof(Brand), "Name"), "Название марки" },

    { (typeof(BrandSpare), "Id"), "ID" },
    { (typeof(BrandSpare), "Name"), "Название марки запчастей" },

    { (typeof(Client), "Id"), "ID" },
    { (typeof(Client), "IdCity"), "Город" },
    { (typeof(Client), "IdStreet"), "Улица" },
    { (typeof(Client), "LastName"), "Фамилия" },
    { (typeof(Client), "FirstName"), "Имя" },
    { (typeof(Client), "BirthDate"), "Дата рождения" },
    { (typeof(Client), "PassportSeries"), "Серия паспорта" },
    { (typeof(Client), "PassportNumber"), "Номер" },
    { (typeof(Client), "PassportIssuedBy"), "Кем выдан" },
    { (typeof(Client), "NumberHome"), "Номер дома" },

    { (typeof(Contract), "Id"), "ID" },
    { (typeof(Contract), "IdBrand"), "Название производителя" },
    { (typeof(Contract), "IdLegalEntity"), "Название Юр лица" },
    { (typeof(Contract), "Name"), "Название Банка" },
    { (typeof(Contract), "ContractNume"), "Номер договора" },
    { (typeof(Contract), "DepartamentPhone"), "Телефон" },

    { (typeof(Country), "Id"), "ID" },
    { (typeof(Country), "Name"), "Название страны" },

    { (typeof(Defect), "Id"), "ID" },
    { (typeof(Defect), "Name"), "Название неисправности" },

    { (typeof(DefectOrder), "id"), "ID" },
    { (typeof(DefectOrder), "IdDefect"), "Номер неисправности" },
    { (typeof(DefectOrder), "IdOrders"), "Номер заказа" },
    { (typeof(DefectOrder), "Quantity"), "Количество" },

    { (typeof(DiscountCard), "id"), "ID" },
    { (typeof(DiscountCard), "Name"), "Название" },
    { (typeof(DiscountCard), "IdClient"), "Клиент" },

    { (typeof(EmploymentRecord), "Id"), "ID" },
    { (typeof(EmploymentRecord), "IdProfession"), "Профессия" },
    { (typeof(EmploymentRecord), "IdSpecialization"), "Специальность" },
    { (typeof(EmploymentRecord), "IdPost"), "Должность" },
    { (typeof(EmploymentRecord), "IdQualification"), "Квалификация" },
    { (typeof(EmploymentRecord), "IdWorkplace"), "Рабочее место" },
    { (typeof(EmploymentRecord), "HireDate"), "Дата приема" },
    { (typeof(EmploymentRecord), "TerminationDate"), "Дата увольнения" },
    { (typeof(EmploymentRecord), "TransferDate"), "Дата перевода" },
    { (typeof(EmploymentRecord), "IdWorker"), "Сотрудник" },

    { (typeof(Individual), "id"), "ID" },
    { (typeof(Individual), "NumberPhone"), "Телефон" },
    { (typeof(Individual), "IdClient"), "Номер клиента" },

    { (typeof(LegalEntity), "Id"), "Id" },
    { (typeof(LegalEntity), "IdClient"), "Клиент" },
    { (typeof(LegalEntity), "IdBank"), "Банк" },
    { (typeof(LegalEntity), "Name"), "Название юр лица" },
    { (typeof(LegalEntity), "CodeOk"), "Код ОК" },
    { (typeof(LegalEntity), "Abbreviation"), "Аббревиатура" },
    { (typeof(LegalEntity), "BankAccountNum"), "Номер счета банка" },

    { (typeof(Manufacturer), "Id"), "ID" },
    { (typeof(Manufacturer), "Name"), "Название производителя" },

    { (typeof(Post), "Id"), "ID" },
    { (typeof(Post), "Name"), "Название должности " },

    { (typeof(Product), "Id"), "Id" },
    { (typeof(Product), "Name"), "Название изделия" },
    { (typeof(Product), "ServiceLife"), "Срок эксплуатации" },
    { (typeof(Product), "Pfoto"), "Фото" },
    { (typeof(Product), "IdBrand"), "Марка" },
    { (typeof(Product), "IdCountry"), "Страна" },
    { (typeof(Product), "IdProductType"), "Тип" },
    { (typeof(Product), "IdManufacturer"), "Производитель" },

    { (typeof(ProductOrder), "id"), "ID" },
    { (typeof(ProductOrder), "IdProduct"), "Изделие" },
    { (typeof(ProductOrder), "IdOrders"), "Номер заказа" },
    { (typeof(ProductOrder), "Quantity"), "Количество" },

    { (typeof(ProductType), "Id"), "ID" },
    { (typeof(ProductType), "Name"), "Тип изделия" },

    { (typeof(Profession), "Id"), "ID" },
    { (typeof(Profession), "Name"), "Профессия" },

    { (typeof(Qualification), "Id"), "ID" },
    { (typeof(Qualification), "Level"), "Уровень квалификации" },

    { (typeof(Spare), "id"), "ID" },
    { (typeof(Spare), "IdBrandSpare"), "Марка запчасти" },
    { (typeof(Spare), "Name"), "Название запчасти" },
    { (typeof(Spare), "Price"), "Цена" },

    { (typeof(SpareOrder), "id"), "ID" },
    { (typeof(SpareOrder), "IdSpare"), "Запчасть" },
    { (typeof(SpareOrder), "IdOrders"), "Заказ" },
    { (typeof(SpareOrder), "Quantity"), "Количество" },

    { (typeof(Specialization), "Id"), "ID" },
    { (typeof(Specialization), "Name"), "Название специальности" },

    { (typeof(Street), "Id"), "ID" },
    { (typeof(Street), "Name"), "Название улицы" },

    { (typeof(Workplace), "Id"), "ID" },
    { (typeof(Workplace), "Name"), "Название рабочего места" },

    { (typeof(Worker), "Id"), "ID" },
    { (typeof(Worker), "FirstName"), "Фамилия" },
    { (typeof(Worker), "IdCity"), "Город" },
    { (typeof(Worker), "IdStreet"), "Улица" },
    { (typeof(Worker), "LastName"), "Имя" },
    { (typeof(Worker), "Patronymic"), "Отчество" },
    { (typeof(Worker), "HouseNumber"), "Номер дома" },
    { (typeof(Worker), "Experience"), "Опыт" },
    { (typeof(Worker), "BirthDate"), "Дата рождения" },
};

        public static string GetHeader(Type entityType, string propertyName)
        { 
            return _russianHeaders.TryGetValue((entityType, propertyName), out var header) ? header : propertyName;
        }
    }
}
