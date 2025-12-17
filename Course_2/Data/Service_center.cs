using System;
using System.Collections.Generic;
using System.Configuration;
using Course_2.Models;
using Microsoft.EntityFrameworkCore;

namespace Course_2.Data;

public partial class Service_center : DbContext
{
    public Service_center()
    {
    }

    public Service_center(DbContextOptions<Service_center> options)
        : base(options)
    {
      
    }

    public virtual DbSet<Bank> Banks { get; set; }

    public virtual DbSet<Brand> Brands { get; set; }

    public virtual DbSet<BrandSpare> BrandSpares { get; set; }

    public virtual DbSet<City> Cities { get; set; }

    public virtual DbSet<Client> Clients { get; set; }

    public virtual DbSet<Contract> Contracts { get; set; }

    public virtual DbSet<Country> Countries { get; set; }

    public virtual DbSet<Defect> Defects { get; set; }

    public virtual DbSet<DefectOrder> DefectOrders { get; set; }

    public virtual DbSet<DiscountCard> DiscountCards { get; set; }

    public virtual DbSet<EmploymentRecord> EmploymentRecords { get; set; }

    public virtual DbSet<ExpensiveRepair> ExpensiveRepairs { get; set; }

    public virtual DbSet<Individual> Individuals { get; set; }

    public virtual DbSet<InventoryLog> InventoryLogs { get; set; }

    public virtual DbSet<LegalEntity> LegalEntities { get; set; }

    public virtual DbSet<Manufacturer> Manufacturers { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<Post> Posts { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<ProductOrder> ProductOrders { get; set; }

    public virtual DbSet<ProductType> ProductTypes { get; set; }

    public virtual DbSet<Profession> Professions { get; set; }

    public virtual DbSet<Qualification> Qualifications { get; set; }

    public virtual DbSet<Spare> Spares { get; set; }

    public virtual DbSet<Spare10002500> Spare10002500s { get; set; }

    public virtual DbSet<SpareOrder> SpareOrders { get; set; }

    public virtual DbSet<Specialization> Specializations { get; set; }

    public virtual DbSet<Street> Streets { get; set; }

    public virtual DbSet<Test> Tests { get; set; }

    public virtual DbSet<Test1> Test1s { get; set; }

    public virtual DbSet<Test2> Test2s { get; set; }

    public virtual DbSet<Worker> Workers { get; set; }

    public virtual DbSet<Workplace> Workplaces { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=localhost;Database=Service_center;Username=postgres;Password=postgres");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .HasPostgresEnum("event_type", new[] { "прием", "увольнение", "перевод" })
            .HasPostgresEnum("gender_type", new[] { "мужской", "женский" })
            .HasPostgresEnum("status_type", new[] { "активна", "неактивна" })
            .HasPostgresEnum("term_reason", new[] { "по собственному желанию", "по соглашению сторон", "по инициативе работодателя", "в связи с истечением срока", "по состоянию здоровья", "другая причина" });

        modelBuilder.Entity<Bank>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("bank_pkey");

            entity.ToTable("bank");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(30)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Brand>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("brand_pkey");

            entity.ToTable("brand");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(30)
                .HasColumnName("name");
        });

        modelBuilder.Entity<BrandSpare>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("barnd_spare_pkey");

            entity.ToTable("brand_spare");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("nextval('barnd_spare_id_seq'::regclass)")
                .HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(30)
                .HasColumnName("name");
        });

        modelBuilder.Entity<City>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("city_pkey");

            entity.ToTable("city");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(30)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Client>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("client_pkey");

            entity.ToTable("client");

            entity.HasIndex(e => e.PassportSeries, "idx_client_passport_series");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.BirthDate).HasColumnName("birth_date");
            entity.Property(e => e.FirstName)
                .HasMaxLength(30)
                .HasColumnName("first_name");
            entity.Property(e => e.IdCity).HasColumnName("id_city");
            entity.Property(e => e.IdStreet).HasColumnName("id_street");
            entity.Property(e => e.LastName)
                .HasMaxLength(30)
                .HasColumnName("last_name");
            entity.Property(e => e.NumberHome)
                .HasMaxLength(30)
                .HasColumnName("number_home");
            entity.Property(e => e.PassportIssuedBy)
                .HasMaxLength(40)
                .HasColumnName("passport_issued_by");
            entity.Property(e => e.PassportNumber).HasColumnName("passport_number");
            entity.Property(e => e.PassportSeries).HasColumnName("passport_series");
            entity.Property(e => e.Patronymic)
                .HasMaxLength(30)
                .HasColumnName("patronymic");

            entity.HasOne(d => d.IdCityNavigation).WithMany(p => p.Clients)
                .HasForeignKey(d => d.IdCity)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("client_id_city_fkey");

            entity.HasOne(d => d.IdStreetNavigation).WithMany(p => p.Clients)
                .HasForeignKey(d => d.IdStreet)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("client_id_street_fkey");
        });

        modelBuilder.Entity<Contract>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("contract_pkey");

            entity.ToTable("contract");

            entity.HasIndex(e => e.DepartamentPhone, "contract_departament_phone_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ContractNume)
                .HasMaxLength(30)
                .HasColumnName("contract_nume");
            entity.Property(e => e.DepartamentPhone)
                .HasMaxLength(22)
                .HasColumnName("departament_phone");
            entity.Property(e => e.IdBrand).HasColumnName("id_brand");
            entity.Property(e => e.IdLegalEntity).HasColumnName("id_legal_entity");
            entity.Property(e => e.Name)
                .HasMaxLength(30)
                .HasColumnName("name");

            entity.HasOne(d => d.IdBrandNavigation).WithMany(p => p.Contracts)
                .HasForeignKey(d => d.IdBrand)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("contract_id_brand_fkey");

            entity.HasOne(d => d.IdLegalEntityNavigation).WithMany(p => p.Contracts)
                .HasForeignKey(d => d.IdLegalEntity)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("contract_id_legal_entity_fkey");
        });

        modelBuilder.Entity<Country>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("country_pkey");

            entity.ToTable("country");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(30)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Defect>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("defect_pkey");

            entity.ToTable("defect");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(30)
                .HasColumnName("name");
        });

        modelBuilder.Entity<DefectOrder>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("defect_orders_pkey");

            entity.ToTable("defect_orders");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.IdDefect).HasColumnName("id_defect");
            entity.Property(e => e.IdOrders).HasColumnName("id_orders");
            entity.Property(e => e.Quantity)
                .HasPrecision(10, 2)
                .HasColumnName("quantity");

            entity.HasOne(d => d.IdDefectNavigation).WithMany(p => p.DefectOrders)
                .HasForeignKey(d => d.IdDefect)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("defect_orders_id_defect_fkey");

            entity.HasOne(d => d.IdOrdersNavigation).WithMany(p => p.DefectOrders)
                .HasForeignKey(d => d.IdOrders)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("defect_orders_id_orders_fkey");
        });

        modelBuilder.Entity<DiscountCard>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("discount_card_pkey");

            entity.ToTable("discount_card");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.IdClient).HasColumnName("id_client");
            entity.Property(e => e.Name)
                .HasMaxLength(30)
                .HasColumnName("name");

            entity.HasOne(d => d.IdClientNavigation).WithMany(p => p.DiscountCards)
                .HasForeignKey(d => d.IdClient)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("discount_card_id_client_fkey");
        });

        modelBuilder.Entity<EmploymentRecord>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("employment_record_pkey");

            entity.ToTable("employment_record");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.HireDate).HasColumnName("hire_date");
            entity.Property(e => e.IdPost).HasColumnName("id_post");
            entity.Property(e => e.IdProfession).HasColumnName("id_profession");
            entity.Property(e => e.IdQualification).HasColumnName("id_qualification");
            entity.Property(e => e.IdSpecialization).HasColumnName("id_specialization");
            entity.Property(e => e.IdWorker).HasColumnName("id_worker");
            entity.Property(e => e.IdWorkplace).HasColumnName("id_workplace");
            entity.Property(e => e.TerminationDate).HasColumnName("termination_date");
            entity.Property(e => e.TransferDate).HasColumnName("transfer_date");

            entity.HasOne(d => d.IdPostNavigation).WithMany(p => p.EmploymentRecords)
                .HasForeignKey(d => d.IdPost)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("employment_record_id_post_fkey");

            entity.HasOne(d => d.IdProfessionNavigation).WithMany(p => p.EmploymentRecords)
                .HasForeignKey(d => d.IdProfession)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("employment_record_id_profession_fkey");

            entity.HasOne(d => d.IdQualificationNavigation).WithMany(p => p.EmploymentRecords)
                .HasForeignKey(d => d.IdQualification)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("employment_record_id_qualification_fkey");

            entity.HasOne(d => d.IdSpecializationNavigation).WithMany(p => p.EmploymentRecords)
                .HasForeignKey(d => d.IdSpecialization)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("employment_record_id_specialization_fkey");

            entity.HasOne(d => d.IdWorkerNavigation).WithMany(p => p.EmploymentRecords)
                .HasForeignKey(d => d.IdWorker)
                .HasConstraintName("employment_record_id_worker_fkey");

            entity.HasOne(d => d.IdWorkplaceNavigation).WithMany(p => p.EmploymentRecords)
                .HasForeignKey(d => d.IdWorkplace)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("employment_record_id_workplace_fkey");
        });

        modelBuilder.Entity<ExpensiveRepair>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("expensive_repairs");

            entity.Property(e => e.OrderId).HasColumnName("order_id");
            entity.Property(e => e.RepairCost)
                .HasPrecision(10, 2)
                .HasColumnName("repair_cost");
        });

        modelBuilder.Entity<Individual>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("individual_pkey");

            entity.ToTable("individual");

            entity.HasIndex(e => e.NumberPhone, "individual_number_phone_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.IdClient).HasColumnName("id_client");
            entity.Property(e => e.NumberPhone)
                .HasMaxLength(30)
                .HasColumnName("number_phone");

            entity.HasOne(d => d.IdClientNavigation).WithMany(p => p.Individuals)
                .HasForeignKey(d => d.IdClient)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("individual_id_client_fkey");
        });

        modelBuilder.Entity<InventoryLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("inventory_log_pkey");

            entity.ToTable("inventory_log");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.IdOrder).HasColumnName("id_order");
            entity.Property(e => e.IdSpare).HasColumnName("id_spare");
            entity.Property(e => e.OperationDate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("operation_date");
            entity.Property(e => e.OperationType)
                .HasMaxLength(50)
                .HasColumnName("operation_type");
            entity.Property(e => e.Quantity).HasColumnName("quantity");

            entity.HasOne(d => d.IdOrderNavigation).WithMany(p => p.InventoryLogs)
                .HasForeignKey(d => d.IdOrder)
                .HasConstraintName("inventory_log_id_order_fkey");

            entity.HasOne(d => d.IdSpareNavigation).WithMany(p => p.InventoryLogs)
                .HasForeignKey(d => d.IdSpare)
                .HasConstraintName("inventory_log_id_spare_fkey");
        });

        modelBuilder.Entity<LegalEntity>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("legal_entity_pkey");

            entity.ToTable("legal_entity");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Abbreviation)
                .HasMaxLength(30)
                .HasColumnName("abbreviation");
            entity.Property(e => e.BankAccountNum)
                .HasMaxLength(30)
                .HasColumnName("bank_account_num");
            entity.Property(e => e.CodeOk)
                .HasMaxLength(30)
                .HasColumnName("code_ok");
            entity.Property(e => e.IdBank).HasColumnName("id_bank");
            entity.Property(e => e.IdClient).HasColumnName("id_client");
            entity.Property(e => e.Name)
                .HasMaxLength(30)
                .HasColumnName("name");

            entity.HasOne(d => d.IdBankNavigation).WithMany(p => p.LegalEntities)
                .HasForeignKey(d => d.IdBank)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("legal_entity_id_bank_fkey");

            entity.HasOne(d => d.IdClientNavigation).WithMany(p => p.LegalEntities)
                .HasForeignKey(d => d.IdClient)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("legal_entity_id_client_fkey");
        });

        modelBuilder.Entity<Manufacturer>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("manufacturer_brand_pkey");

            entity.ToTable("manufacturer");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("nextval('manufacturer_brand_id_seq'::regclass)")
                .HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(30)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("orders_pkey");

            entity.ToTable("orders");

            entity.HasIndex(e => e.RepairCost, "idx_orders_repair_cost");

            entity.HasIndex(e => new { e.IdClient, e.RepairCost }, "idx_ordesr_client_cost");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.HireDate).HasColumnName("hire_date");
            entity.Property(e => e.IdClient).HasColumnName("id_client");
            entity.Property(e => e.IdWorker).HasColumnName("id_worker");
            entity.Property(e => e.IssueDate).HasColumnName("issue_date");
            entity.Property(e => e.RepairCost)
                .HasPrecision(10, 2)
                .HasColumnName("repair_cost");
            entity.Property(e => e.RepairDuration).HasColumnName("repair_duration");

            entity.HasOne(d => d.IdClientNavigation).WithMany(p => p.Orders)
                .HasForeignKey(d => d.IdClient)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("orders_id_client_fkey");

            entity.HasOne(d => d.IdWorkerNavigation).WithMany(p => p.Orders)
                .HasForeignKey(d => d.IdWorker)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("orders_id_worker_fkey");
        });

        modelBuilder.Entity<Post>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("post_pkey");

            entity.ToTable("post");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(30)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("product_pkey");

            entity.ToTable("product");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.IdBrand).HasColumnName("id_brand");
            entity.Property(e => e.IdCountry).HasColumnName("id_country");
            entity.Property(e => e.IdManufacturer).HasColumnName("id_manufacturer");
            entity.Property(e => e.IdProductType).HasColumnName("id_product_type");
            entity.Property(e => e.Name)
                .HasMaxLength(30)
                .HasColumnName("name");
            entity.Property(e => e.Pfoto)
                .HasMaxLength(255)
                .HasColumnName("pfoto");
            entity.Property(e => e.ServiceLife)
                .HasDefaultValueSql("0")
                .HasColumnName("service_life");

            entity.HasOne(d => d.IdBrandNavigation).WithMany(p => p.Products)
                .HasForeignKey(d => d.IdBrand)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("product_id_brand_fkey");

            entity.HasOne(d => d.IdCountryNavigation).WithMany(p => p.Products)
                .HasForeignKey(d => d.IdCountry)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("product_id_country_fkey");

            entity.HasOne(d => d.IdManufacturerNavigation).WithMany(p => p.Products)
                .HasForeignKey(d => d.IdManufacturer)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("product_id_manufacturer_brand_fkey");

            entity.HasOne(d => d.IdProductTypeNavigation).WithMany(p => p.Products)
                .HasForeignKey(d => d.IdProductType)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("product_id_product_type_fkey");
        });

        modelBuilder.Entity<ProductOrder>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("product_orders_pkey");

            entity.ToTable("product_orders");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.IdOrders).HasColumnName("id_orders");
            entity.Property(e => e.IdProduct).HasColumnName("id_product");
            entity.Property(e => e.Quantity).HasColumnName("quantity");

            entity.HasOne(d => d.IdOrdersNavigation).WithMany(p => p.ProductOrders)
                .HasForeignKey(d => d.IdOrders)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("product_orders_id_orders_fkey");

            entity.HasOne(d => d.IdProductNavigation).WithMany(p => p.ProductOrders)
                .HasForeignKey(d => d.IdProduct)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("product_orders_id_product_fkey");
        });

        modelBuilder.Entity<ProductType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("product_type_pkey");

            entity.ToTable("product_type");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(30)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Profession>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("profession_pkey");

            entity.ToTable("profession");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(45)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Qualification>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("qualification_pkey");

            entity.ToTable("qualification");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Level)
                .HasMaxLength(30)
                .HasColumnName("level");
        });

        modelBuilder.Entity<Spare>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("spare_pkey");

            entity.ToTable("spare");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.IdBrandSpare).HasColumnName("id_brand_spare");
            entity.Property(e => e.Name)
                .HasMaxLength(30)
                .HasColumnName("name");
            entity.Property(e => e.Price)
                .HasPrecision(10, 2)
                .HasColumnName("price");

            entity.HasOne(d => d.IdBrandSpareNavigation).WithMany(p => p.Spares)
                .HasForeignKey(d => d.IdBrandSpare)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("spare_id_brand_spare_fkey");
        });

        modelBuilder.Entity<Spare10002500>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("spare_1000_2500");

            entity.Property(e => e.Price)
                .HasPrecision(10, 2)
                .HasColumnName("price");
        });

        modelBuilder.Entity<SpareOrder>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("spare_orders_pkey");

            entity.ToTable("spare_orders");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.IdOrders).HasColumnName("id_orders");
            entity.Property(e => e.IdSpare).HasColumnName("id_spare");
            entity.Property(e => e.Quantity)
                .HasPrecision(10, 2)
                .HasColumnName("quantity");

            entity.HasOne(d => d.IdOrdersNavigation).WithMany(p => p.SpareOrders)
                .HasForeignKey(d => d.IdOrders)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("spare_orders_id_orders_fkey");

            entity.HasOne(d => d.IdSpareNavigation).WithMany(p => p.SpareOrders)
                .HasForeignKey(d => d.IdSpare)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("spare_orders_id_spare_fkey");
        });

        modelBuilder.Entity<Specialization>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("specialization_pkey");

            entity.ToTable("specialization");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(30)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Street>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("street_pkey");

            entity.ToTable("street");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(30)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Test>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("test");

            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Test1>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("test_1");

            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Test2>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("test2");

            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Worker>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("worker_pkey");

            entity.ToTable("worker");

            entity.HasIndex(e => e.Id, "idx_worker_id");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.BirthDate).HasColumnName("birth_date");
            entity.Property(e => e.Experience)
                .HasDefaultValueSql("0")
                .HasColumnName("experience");
            entity.Property(e => e.FirstName)
                .HasMaxLength(30)
                .HasColumnName("first_name");
            entity.Property(e => e.HouseNumber)
                .HasMaxLength(20)
                .HasColumnName("house_number");
            entity.Property(e => e.IdCity).HasColumnName("id_city");
            entity.Property(e => e.IdStreet).HasColumnName("id_street");
            entity.Property(e => e.LastName)
                .HasMaxLength(30)
                .HasColumnName("last_name");
            entity.Property(e => e.Patronymic)
                .HasMaxLength(30)
                .HasColumnName("patronymic");

            entity.HasOne(d => d.IdCityNavigation).WithMany(p => p.Workers)
                .HasForeignKey(d => d.IdCity)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("worker_id_city_fkey");

            entity.HasOne(d => d.IdStreetNavigation).WithMany(p => p.Workers)
                .HasForeignKey(d => d.IdStreet)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("worker_id_street_fkey");
        });

        modelBuilder.Entity<Workplace>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("workplace_pkey");

            entity.ToTable("workplace");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(30)
                .HasColumnName("name");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
