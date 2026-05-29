using Lab9MK.Data;
using Lab9MK.Models;
using Lab9MK.Services;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;

namespace Lab9MK.ViewModels
{

    public class ContactsListViewModel : ObservableObject
    {

        private readonly PhoneBookDbDeys2307g1Context _context;
        public ObservableCollection<Contact> Contacts { get; set; }

        

        private readonly IDialogService _dialogService;

        private string _name = "";
        public string Name
        {
            get => _name;
            set => Set(ref _name, value);
        }

        private string _phone = "";
        public string Phone
        {
            get => _phone;
            set => Set(ref _phone, value);
        }

        private Contact? _selectedContact;
        public Contact? SelectedContact
        {
            get => _selectedContact;
            set => Set(ref _selectedContact, value);
        }

        public RelayCommand AddCommand { get; }
        public RelayCommand DeleteCommand { get; }

        public ContactsListViewModel(PhoneBookDbDeys2307g1Context context, IDialogService dialogService)
        {
            _context = context;
            Contacts = new ObservableCollection<Contact>(
            _context.Contacts.ToList()); //один из вариантов
            _dialogService = dialogService;

            AddCommand = new RelayCommand(Add, CanAdd);
            DeleteCommand = new RelayCommand(Delete, CanDelete);
        }

        private void Add()
        {
            if (Contacts.Any(c => c.Phone == Phone))
            {
                _dialogService.ShowWarning("Такой номер уже есть!");
                return;
            }

            try
            {
                Contacts.Add(new Contact(Name, Phone));
                _dialogService.ShowInfo("Контакт добавлен");

                Name = "";
                Phone = "";
            }
            catch
            {
                _dialogService.ShowError("Ошибка");
            }
        }

        private bool CanAdd()
        {
            return !string.IsNullOrWhiteSpace(Name)
                && !string.IsNullOrWhiteSpace(Phone);
        }

        private void Delete()
        {
            if (SelectedContact == null) return;

            if (!_dialogService.ShowConfirmation("Удалить контакт?"))
                return;

            Contacts.Remove(SelectedContact);
        }

        private bool CanDelete()
        {
            return SelectedContact != null;
        }
    }
}