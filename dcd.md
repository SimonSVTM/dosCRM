```mermaid

classDiagram

%%Relationships between domain entities

    Customer "1"-->"0..*" ContactPerson
    Customer "1"-->"0..*" Assignment
    Assignment "1"-->"1" Agreement
    Assignment "1"-->"0..*" AssignmentNote
    Assignment --> Status
    Agreement --> ReportingPeriod
 
%% Domain entities and their methods

    class Customer{
      +int CustomerId
      +string Name
      +string Address
      +string PostalCode
      +string City
      +addContactPerson()
      +addAssignment()
      +getActiveAssignments()
    }
    class ContactPerson{
      +int ContactPersonId
      +int CustomerId
      +string Name
      +string JobTitle
      +string Email
      +string Phone
      +updateContactInfo()
    }
    class Assignment{
      +int AssignmentId
      +int CustomerId
      +string Title
      +string Description
      +string Status
      +addNote()
      +updateStatus()
      +createAgreement()
    }
    class Agreement{
        +int AssignmentId
        +DateTime ValidFrom
        +DateTime ValidTo
        +decimal HourlyRate
        +bool TransportBillable
        +decimal TransportHourlyRate
        +ReportingPeriod ReportingPeriod
        +isActive()
        +updateHourlyRate()
        +updateReportingPeriod()

    }
 
    class AssignmentNote{
        +int NoteId
        +int AssignmentId
        +string Description
        +datetime CreatedDate
        +editNote()
    }
    class Status{
        <<enumeration>>
        Aktiv
        Afsluttet
        Annulleret
    }
    class ReportingPeriod{
        <<enumeration>>
        Ugentlig
        Hver2Uge
        Månedlig
    }
 
%% Relationships between repositories and domain entities

ICustomerRepository ..> Customer
IContactPersonRepository ..> ContactPerson
IAssignmentRepository ..> Assignment
IAgreementRepository ..> Agreement
IAssignmentNoteRepository ..> AssignmentNote

%% Repository interfaces and their methods

    class ICustomerRepository{
      Customer Create(Customer customer)
      Customer? GetById(int id)
      List<Customer> GetAll()
      List<Customer> Search(string searchTerm)
      void Update(Customer customer)
      void Delete(int customerId)
    }

    class IContactPersonRepository{
      ContactPerson Create(ContactPerson contactPerson)
      ContactPerson? GetById(int id)
      List<ContactPerson> GetByCustomer(int customerId)
      void Update(ContactPerson contactPerson)
      void Delete(int contactPersonId)
    }

    class IAssignmentRepository{
      Assignment Create(Assignment assignment)
      Assignment? GetById(int id)
      List<Assignment> GetByCustomer(int customerId)
      void Update(Assignment assignment)
      void Delete(int assignmentId)
    }

    class IAgreementRepository{
      Agreement Create(Agreement agreement)
      Agreement? GetByAssignment(int assignmentId)
      void Update(Agreement agreement)
      void Delete(int assignmentId)
    }

    class IAssignmentNoteRepository{
      AssignmentNote Create(AssignmentNote assignmentNote)
      AssignmentNote? GetById(int noteId)
      List<AssignmentNote> GetByAssignment(int AssignmentId)
      void Update(AssignmentNote note)
      void Delete(int noteId)
    }

    %% Relationships between ViewModels, Views, and Repositories

    ViewModelBase <|-- MainViewModel

    ViewModelBase <|-- CustomerListViewModel
    ViewModelBase <|-- CreateCustomerViewModel
    ViewModelBase <|-- CustomerDetailsViewModel
    ViewModelBase <|-- EditCustomerViewModel

    CustomerListView --> CustomerListViewModel
    CustomerDetailsView --> CustomerDetailsViewModel
    CreateCustomerView --> CreateCustomerViewModel
    EditCustomerView --> EditCustomerViewModel

    CustomerListViewModel --> ICustomerRepository
    CustomerDetailsViewModel --> ICustomerRepository
    CreateCustomerViewModel --> ICustomerRepository
    EditCustomerViewModel --> ICustomerRepository


    %% ViewModels and Views

    class MainViewModel
    class ViewModelBase

    class CustomerListViewModel
    class CreateCustomerViewModel
    class CustomerDetailsViewModel
    class EditCustomerViewModel
    
    class CreateCustomerView
    class CustomerDetailsView
    class CustomerListView
    class EditCustomerView

    ```