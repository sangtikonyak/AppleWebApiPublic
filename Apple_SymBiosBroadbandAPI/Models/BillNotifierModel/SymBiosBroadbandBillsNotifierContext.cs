using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace SymBiosBroadbandAPI2.Models.BillNotifierModel
{
    public partial class SymBiosBroadbandBillsNotifierContext : DbContext
    {
        public SymBiosBroadbandBillsNotifierContext()
        {
        }

        public SymBiosBroadbandBillsNotifierContext(DbContextOptions<SymBiosBroadbandBillsNotifierContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Bill> Bills { get; set; } = null!;
        public virtual DbSet<December2022bill> December2022bills { get; set; } = null!;
        public virtual DbSet<Errorlog> Errorlogs { get; set; } = null!;
        public virtual DbSet<Invalidemail> Invalidemails { get; set; } = null!;
        public virtual DbSet<MailQueue> MailQueues { get; set; } = null!;
        public virtual DbSet<MailQueue1> MailQueue1s { get; set; } = null!;
        public virtual DbSet<MailQueue2> MailQueue2s { get; set; } = null!;
        public virtual DbSet<MailQueue4> MailQueue4s { get; set; } = null!;
        public virtual DbSet<MailQueueArchive> MailQueueArchives { get; set; } = null!;
        public virtual DbSet<MailQueueJune2024> MailQueueJune2024s { get; set; } = null!;
        public virtual DbSet<MailQueueTemp> MailQueueTemps { get; set; } = null!;
        public virtual DbSet<MailQueueTemp1> MailQueueTemp1s { get; set; } = null!;
        public virtual DbSet<MailQueueTemp2> MailQueueTemp2s { get; set; } = null!;
        public virtual DbSet<MonthlyMobileAppTransaction> MonthlyMobileAppTransactions { get; set; } = null!;
        public virtual DbSet<Onlinepaymentclientdetail> Onlinepaymentclientdetails { get; set; } = null!;
        public virtual DbSet<Onlinepaymentclientdetails2> Onlinepaymentclientdetails2s { get; set; } = null!;
        public virtual DbSet<Onlinepaymentclientdetails3> Onlinepaymentclientdetails3s { get; set; } = null!;
        public virtual DbSet<Onlinepaymentclientdetails4> Onlinepaymentclientdetails4s { get; set; } = null!;
        public virtual DbSet<Onlineqrpayment> Onlineqrpayments { get; set; } = null!;
        public virtual DbSet<Onlineqrpaymentclientdetail> Onlineqrpaymentclientdetails { get; set; } = null!;
        public virtual DbSet<Onlineqrpaymentclientdetails1> Onlineqrpaymentclientdetails1s { get; set; } = null!;
        public virtual DbSet<Onlineqrpaymentclientdetails2> Onlineqrpaymentclientdetails2s { get; set; } = null!;
        public virtual DbSet<Onlineqrpaymentclientdetails3> Onlineqrpaymentclientdetails3s { get; set; } = null!;
        public virtual DbSet<PayTmresponseLog> PayTmresponseLogs { get; set; } = null!;
        public virtual DbSet<PayU> PayUs { get; set; } = null!;
        public virtual DbSet<PayUtransaction> PayUtransactions { get; set; } = null!;
        public virtual DbSet<PaytmMobileAppLog> PaytmMobileAppLogs { get; set; } = null!;
        public virtual DbSet<PaytmTransactionDetailsMobileApp> PaytmTransactionDetailsMobileApps { get; set; } = null!;
        public virtual DbSet<Timetest> Timetests { get; set; } = null!;
        public virtual DbSet<Tmpemailcampaign> Tmpemailcampaigns { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
               // optionsBuilder.UseSqlServer("Server=223.27.120.20;Database=SymBiosBroadbandBillsNotifier;User=sa;Password=symdbadmin678;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Bill>(entity =>
            {
                entity.Property(e => e.Id)
                    .ValueGeneratedNever()
                    .HasColumnName("ID");

                entity.Property(e => e.BillDate).HasColumnType("datetime");

                entity.Property(e => e.BillFileUrlName)
                    .HasMaxLength(500)
                    .HasColumnName("BILL_FILE_URL_NAME");

                entity.Property(e => e.BillNumber).HasMaxLength(50);

                entity.Property(e => e.Billcycleid).HasColumnName("billcycleid");

                entity.Property(e => e.Billenddate)
                    .HasColumnType("datetime")
                    .HasColumnName("billenddate");

                entity.Property(e => e.Billfilename)
                    .HasMaxLength(200)
                    .HasColumnName("BILLFILENAME");

                entity.Property(e => e.BillingMonth).HasMaxLength(50);

                entity.Property(e => e.Billplanid)
                    .HasMaxLength(50)
                    .HasColumnName("BILLPLANID");

                entity.Property(e => e.Billstartdate).HasColumnType("datetime");

                entity.Property(e => e.CreatedTimestamp)
                    .HasColumnType("datetime")
                    .HasColumnName("createdTimestamp")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.DeliveryTimestamp).HasColumnType("datetime");

                entity.Property(e => e.Duedate1)
                    .HasColumnType("date")
                    .HasColumnName("DUEDATE1");

                entity.Property(e => e.Duedate2)
                    .HasColumnType("date")
                    .HasColumnName("DUEDATE2");

                entity.Property(e => e.EmailId)
                    .HasMaxLength(50)
                    .HasColumnName("EmailID");

                entity.Property(e => e.EmailSentFrom).HasMaxLength(100);

                entity.Property(e => e.IsInvalidEmail).HasColumnName("isInvalidEmail");

                entity.Property(e => e.LocationCode).HasMaxLength(5);

                entity.Property(e => e.MailDeliveryStatus)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasDefaultValueSql("('P')")
                    .IsFixedLength()
                    .HasComment("P=pending, D=delivered, F=delivery failed");

                entity.Property(e => e.Mobilenumber)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("mobilenumber");

                entity.Property(e => e.Name).HasMaxLength(250);

                entity.Property(e => e.Pdfbillfullpath)
                    .HasMaxLength(500)
                    .HasColumnName("PDFBILLFULLPATH");

                entity.Property(e => e.Pdfgenerated).HasColumnName("PDFGenerated");

                entity.Property(e => e.Qrdata)
                    .HasMaxLength(200)
                    .HasColumnName("QRDATA");

                entity.Property(e => e.Qrid)
                    .HasMaxLength(100)
                    .HasColumnName("QRID");

                entity.Property(e => e.Qrimage)
                    .HasMaxLength(2500)
                    .HasColumnName("QRImage");

                entity.Property(e => e.Qrname)
                    .HasMaxLength(50)
                    .HasColumnName("QRNAME");

                entity.Property(e => e.Qrorderid)
                    .HasMaxLength(200)
                    .HasColumnName("QRorderid");

                entity.Property(e => e.Qrpath)
                    .HasMaxLength(200)
                    .HasColumnName("QRPATH");

                entity.Property(e => e.Remarks).HasMaxLength(500);

                entity.Property(e => e.Status).HasMaxLength(10);

                entity.Property(e => e.Totaloutstanding).HasColumnName("totaloutstanding");

                entity.Property(e => e.Totaloutstandingwithlatefine).HasColumnName("TOTALOUTSTANDINGWITHLATEFINE");

                entity.Property(e => e.Totaloutstandingwithlatefine2).HasColumnName("TOTALOUTSTANDINGWITHLATEFINE2");

                entity.Property(e => e.Userid)
                    .HasMaxLength(12)
                    .HasColumnName("userid");

                entity.Property(e => e.Username)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("username");

                entity.Property(e => e.Whatsappnumber)
                    .HasMaxLength(15)
                    .HasColumnName("whatsappnumber");
            });

            modelBuilder.Entity<December2022bill>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("december2022bills");

                entity.Property(e => e.Deliverytimestamp)
                    .HasColumnType("datetime")
                    .HasColumnName("deliverytimestamp");

                entity.Property(e => e.Emailid)
                    .HasMaxLength(255)
                    .HasColumnName("emailid");

                entity.Property(e => e.Emailsentfrom)
                    .HasMaxLength(255)
                    .HasColumnName("emailsentfrom");

                entity.Property(e => e.F1).HasMaxLength(255);
            });

            modelBuilder.Entity<Errorlog>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("ERRORLOGS");

                entity.Property(e => e.Errordetails).HasColumnName("ERRORDETAILS");

                entity.Property(e => e.Logid)
                    .HasColumnType("numeric(18, 0)")
                    .ValueGeneratedOnAdd()
                    .HasColumnName("LOGID");

                entity.Property(e => e.Modon)
                    .HasColumnType("datetime")
                    .HasColumnName("MODON")
                    .HasDefaultValueSql("(getdate())");
            });

            modelBuilder.Entity<Invalidemail>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("INVALIDEMAILS");

                entity.Property(e => e.BillDate).HasColumnType("datetime");

                entity.Property(e => e.BillNumber).HasMaxLength(50);

                entity.Property(e => e.Billcycleid).HasColumnName("billcycleid");

                entity.Property(e => e.Billenddate)
                    .HasColumnType("datetime")
                    .HasColumnName("billenddate");

                entity.Property(e => e.BillingMonth).HasMaxLength(50);

                entity.Property(e => e.Billstartdate).HasColumnType("datetime");

                entity.Property(e => e.CreatedTimestamp)
                    .HasColumnType("datetime")
                    .HasColumnName("createdTimestamp")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.DeliveryTimestamp).HasColumnType("datetime");

                entity.Property(e => e.EmailId)
                    .HasMaxLength(50)
                    .HasColumnName("EmailID");

                entity.Property(e => e.Id)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("ID");

                entity.Property(e => e.LocationCode)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .IsFixedLength();

                entity.Property(e => e.MailDeliveryStatus)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasDefaultValueSql("('P')")
                    .IsFixedLength()
                    .HasComment("P=pending, D=delivered, F=delivery failed");

                entity.Property(e => e.Mobilenumber)
                    .HasMaxLength(12)
                    .IsUnicode(false)
                    .HasColumnName("mobilenumber");

                entity.Property(e => e.Name).HasMaxLength(100);

                entity.Property(e => e.Remarks).HasMaxLength(4000);

                entity.Property(e => e.Totaloutstanding).HasColumnName("totaloutstanding");

                entity.Property(e => e.Userid)
                    .HasMaxLength(12)
                    .HasColumnName("userid");

                entity.Property(e => e.Username)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("username");
            });

            modelBuilder.Entity<MailQueue>(entity =>
            {
                entity.ToTable("MailQueue");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.BillDate).HasColumnType("datetime");

                entity.Property(e => e.BillFileUrlName)
                    .HasMaxLength(500)
                    .HasColumnName("BILL_FILE_URL_NAME");

                entity.Property(e => e.BillFileUrlNameTemp)
                    .HasMaxLength(500)
                    .HasColumnName("BILL_FILE_URL_NAME_TEMP");

                entity.Property(e => e.BillNumber).HasMaxLength(50);

                entity.Property(e => e.Billcycleid).HasColumnName("billcycleid");

                entity.Property(e => e.Billenddate)
                    .HasColumnType("datetime")
                    .HasColumnName("billenddate");

                entity.Property(e => e.Billfilename)
                    .HasMaxLength(200)
                    .HasColumnName("BILLFILENAME");

                entity.Property(e => e.BillingMonth).HasMaxLength(50);

                entity.Property(e => e.Billplanid)
                    .HasMaxLength(50)
                    .HasColumnName("BILLPLANID");

                entity.Property(e => e.Billstartdate).HasColumnType("datetime");

                entity.Property(e => e.CreatedTimestamp)
                    .HasColumnType("datetime")
                    .HasColumnName("createdTimestamp")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.DeliveryTimestamp).HasColumnType("datetime");

                entity.Property(e => e.Duedate1)
                    .HasColumnType("date")
                    .HasColumnName("DUEDATE1");

                entity.Property(e => e.Duedate2)
                    .HasColumnType("date")
                    .HasColumnName("DUEDATE2");

                entity.Property(e => e.EmailId)
                    .HasMaxLength(50)
                    .HasColumnName("EmailID");

                entity.Property(e => e.EmailSentFrom).HasMaxLength(100);

                entity.Property(e => e.IsInvalidEmail).HasColumnName("isInvalidEmail");

                entity.Property(e => e.LocationCode).HasMaxLength(5);

                entity.Property(e => e.MailDeliveryStatus)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasDefaultValueSql("('P')")
                    .IsFixedLength()
                    .HasComment("P=pending, D=delivered, F=delivery failed");

                entity.Property(e => e.Mobilenumber)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("mobilenumber");

                entity.Property(e => e.Name).HasMaxLength(250);

                entity.Property(e => e.Pdfbillfullpath)
                    .HasMaxLength(500)
                    .HasColumnName("PDFBILLFULLPATH");

                entity.Property(e => e.Pdfgenerated).HasColumnName("PDFGenerated");

                entity.Property(e => e.Qrdata)
                    .HasMaxLength(1000)
                    .HasColumnName("QRDATA");

                entity.Property(e => e.Qrid)
                    .HasMaxLength(100)
                    .HasColumnName("QRID");

                entity.Property(e => e.Qrimage)
                    .HasMaxLength(2500)
                    .HasColumnName("QRImage");

                entity.Property(e => e.Qrname)
                    .HasMaxLength(50)
                    .HasColumnName("QRNAME");

                entity.Property(e => e.Qrorderid)
                    .HasMaxLength(200)
                    .HasColumnName("QRorderid");

                entity.Property(e => e.Qrpath)
                    .HasMaxLength(200)
                    .HasColumnName("QRPATH");

                entity.Property(e => e.Remarks).HasMaxLength(500);

                entity.Property(e => e.Status).HasMaxLength(10);

                entity.Property(e => e.Totaloutstanding).HasColumnName("totaloutstanding");

                entity.Property(e => e.Totaloutstandingwithlatefine).HasColumnName("TOTALOUTSTANDINGWITHLATEFINE");

                entity.Property(e => e.Totaloutstandingwithlatefine2).HasColumnName("TOTALOUTSTANDINGWITHLATEFINE2");

                entity.Property(e => e.Userid)
                    .HasMaxLength(12)
                    .HasColumnName("userid");

                entity.Property(e => e.Username)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("username");

                entity.Property(e => e.Whatsappnumber)
                    .HasMaxLength(15)
                    .HasColumnName("whatsappnumber");
            });

            modelBuilder.Entity<MailQueue1>(entity =>
            {
                entity.ToTable("MailQueue1");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.BillDate).HasColumnType("datetime");

                entity.Property(e => e.BillFileUrlName)
                    .HasMaxLength(500)
                    .HasColumnName("BILL_FILE_URL_NAME");

                entity.Property(e => e.BillNumber).HasMaxLength(50);

                entity.Property(e => e.Billcycleid).HasColumnName("billcycleid");

                entity.Property(e => e.Billenddate)
                    .HasColumnType("datetime")
                    .HasColumnName("billenddate");

                entity.Property(e => e.Billfilename)
                    .HasMaxLength(200)
                    .HasColumnName("BILLFILENAME");

                entity.Property(e => e.BillingMonth).HasMaxLength(50);

                entity.Property(e => e.Billplanid)
                    .HasMaxLength(50)
                    .HasColumnName("BILLPLANID");

                entity.Property(e => e.Billstartdate).HasColumnType("datetime");

                entity.Property(e => e.CreatedTimestamp)
                    .HasColumnType("datetime")
                    .HasColumnName("createdTimestamp")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.DeliveryTimestamp).HasColumnType("datetime");

                entity.Property(e => e.Duedate1)
                    .HasColumnType("date")
                    .HasColumnName("DUEDATE1");

                entity.Property(e => e.Duedate2)
                    .HasColumnType("date")
                    .HasColumnName("DUEDATE2");

                entity.Property(e => e.EmailId)
                    .HasMaxLength(50)
                    .HasColumnName("EmailID");

                entity.Property(e => e.EmailSentFrom).HasMaxLength(100);

                entity.Property(e => e.IsInvalidEmail).HasColumnName("isInvalidEmail");

                entity.Property(e => e.LocationCode).HasMaxLength(5);

                entity.Property(e => e.MailDeliveryStatus)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasDefaultValueSql("('P')")
                    .IsFixedLength();

                entity.Property(e => e.Mobilenumber)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("mobilenumber");

                entity.Property(e => e.Name).HasMaxLength(250);

                entity.Property(e => e.Pdfbillfullpath)
                    .HasMaxLength(500)
                    .HasColumnName("PDFBILLFULLPATH");

                entity.Property(e => e.Pdfgenerated).HasColumnName("PDFGenerated");

                entity.Property(e => e.Qrdata)
                    .HasMaxLength(200)
                    .HasColumnName("QRDATA");

                entity.Property(e => e.Qrid)
                    .HasMaxLength(100)
                    .HasColumnName("QRID");

                entity.Property(e => e.Qrimage)
                    .HasMaxLength(2500)
                    .HasColumnName("QRImage");

                entity.Property(e => e.Qrname)
                    .HasMaxLength(50)
                    .HasColumnName("QRNAME");

                entity.Property(e => e.Qrorderid)
                    .HasMaxLength(200)
                    .HasColumnName("QRorderid");

                entity.Property(e => e.Qrpath)
                    .HasMaxLength(200)
                    .HasColumnName("QRPATH");

                entity.Property(e => e.Remarks).HasMaxLength(500);

                entity.Property(e => e.Status).HasMaxLength(10);

                entity.Property(e => e.Totaloutstanding).HasColumnName("totaloutstanding");

                entity.Property(e => e.Totaloutstandingwithlatefine).HasColumnName("TOTALOUTSTANDINGWITHLATEFINE");

                entity.Property(e => e.Totaloutstandingwithlatefine2).HasColumnName("TOTALOUTSTANDINGWITHLATEFINE2");

                entity.Property(e => e.Userid)
                    .HasMaxLength(12)
                    .HasColumnName("userid");

                entity.Property(e => e.Username)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("username");

                entity.Property(e => e.Whatsappnumber)
                    .HasMaxLength(15)
                    .HasColumnName("whatsappnumber");
            });

            modelBuilder.Entity<MailQueue2>(entity =>
            {
                entity.ToTable("MailQueue2");

                entity.Property(e => e.Id)
                    .ValueGeneratedNever()
                    .HasColumnName("ID");

                entity.Property(e => e.BillDate).HasColumnType("datetime");

                entity.Property(e => e.BillFileUrlName)
                    .HasMaxLength(500)
                    .HasColumnName("BILL_FILE_URL_NAME");

                entity.Property(e => e.BillNumber).HasMaxLength(50);

                entity.Property(e => e.Billcycleid).HasColumnName("billcycleid");

                entity.Property(e => e.Billenddate)
                    .HasColumnType("datetime")
                    .HasColumnName("billenddate");

                entity.Property(e => e.Billfilename)
                    .HasMaxLength(200)
                    .HasColumnName("BILLFILENAME");

                entity.Property(e => e.BillingMonth).HasMaxLength(50);

                entity.Property(e => e.Billplanid)
                    .HasMaxLength(50)
                    .HasColumnName("BILLPLANID");

                entity.Property(e => e.Billstartdate).HasColumnType("datetime");

                entity.Property(e => e.CreatedTimestamp)
                    .HasColumnType("datetime")
                    .HasColumnName("createdTimestamp");

                entity.Property(e => e.DeliveryTimestamp).HasColumnType("datetime");

                entity.Property(e => e.EmailId)
                    .HasMaxLength(50)
                    .HasColumnName("EmailID");

                entity.Property(e => e.EmailSentFrom).HasMaxLength(100);

                entity.Property(e => e.IsInvalidEmail).HasColumnName("isInvalidEmail");

                entity.Property(e => e.LocationCode).HasMaxLength(5);

                entity.Property(e => e.MailDeliveryStatus)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .IsFixedLength();

                entity.Property(e => e.Mobilenumber)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("mobilenumber");

                entity.Property(e => e.Name).HasMaxLength(250);

                entity.Property(e => e.Pdfbillfullpath)
                    .HasMaxLength(500)
                    .HasColumnName("PDFBILLFULLPATH");

                entity.Property(e => e.Pdfgenerated).HasColumnName("PDFGenerated");

                entity.Property(e => e.Qrdata)
                    .HasMaxLength(200)
                    .HasColumnName("QRDATA");

                entity.Property(e => e.Qrid)
                    .HasMaxLength(100)
                    .HasColumnName("QRID");

                entity.Property(e => e.Qrimage)
                    .HasMaxLength(2500)
                    .HasColumnName("QRImage");

                entity.Property(e => e.Qrname)
                    .HasMaxLength(50)
                    .HasColumnName("QRNAME");

                entity.Property(e => e.Qrorderid)
                    .HasMaxLength(200)
                    .HasColumnName("QRorderid");

                entity.Property(e => e.Qrpath)
                    .HasMaxLength(200)
                    .HasColumnName("QRPATH");

                entity.Property(e => e.Remarks).HasMaxLength(500);

                entity.Property(e => e.Status).HasMaxLength(10);

                entity.Property(e => e.Totaloutstanding).HasColumnName("totaloutstanding");

                entity.Property(e => e.Totaloutstandingwithlatefine).HasColumnName("TOTALOUTSTANDINGWITHLATEFINE");

                entity.Property(e => e.Userid)
                    .HasMaxLength(12)
                    .HasColumnName("userid");

                entity.Property(e => e.Username)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("username");

                entity.Property(e => e.Whatsappnumber)
                    .HasMaxLength(15)
                    .HasColumnName("whatsappnumber");
            });

            modelBuilder.Entity<MailQueue4>(entity =>
            {
                entity.ToTable("MailQueue4");

                entity.Property(e => e.Id)
                    .ValueGeneratedNever()
                    .HasColumnName("ID");

                entity.Property(e => e.BillDate).HasColumnType("datetime");

                entity.Property(e => e.BillFileUrlName)
                    .HasMaxLength(500)
                    .HasColumnName("BILL_FILE_URL_NAME");

                entity.Property(e => e.BillFileUrlNameTemp)
                    .HasMaxLength(500)
                    .HasColumnName("BILL_FILE_URL_NAME_TEMP");

                entity.Property(e => e.BillNumber).HasMaxLength(50);

                entity.Property(e => e.Billcycleid).HasColumnName("billcycleid");

                entity.Property(e => e.Billenddate)
                    .HasColumnType("datetime")
                    .HasColumnName("billenddate");

                entity.Property(e => e.Billfilename)
                    .HasMaxLength(200)
                    .HasColumnName("BILLFILENAME");

                entity.Property(e => e.BillingMonth).HasMaxLength(50);

                entity.Property(e => e.Billplanid)
                    .HasMaxLength(50)
                    .HasColumnName("BILLPLANID");

                entity.Property(e => e.Billstartdate).HasColumnType("datetime");

                entity.Property(e => e.CreatedTimestamp)
                    .HasColumnType("datetime")
                    .HasColumnName("createdTimestamp");

                entity.Property(e => e.DeliveryTimestamp).HasColumnType("datetime");

                entity.Property(e => e.Duedate1)
                    .HasColumnType("date")
                    .HasColumnName("DUEDATE1");

                entity.Property(e => e.Duedate2)
                    .HasColumnType("date")
                    .HasColumnName("DUEDATE2");

                entity.Property(e => e.EmailId)
                    .HasMaxLength(50)
                    .HasColumnName("EmailID");

                entity.Property(e => e.EmailSentFrom).HasMaxLength(100);

                entity.Property(e => e.IsInvalidEmail).HasColumnName("isInvalidEmail");

                entity.Property(e => e.LocationCode).HasMaxLength(5);

                entity.Property(e => e.MailDeliveryStatus)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .IsFixedLength();

                entity.Property(e => e.Mobilenumber)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("mobilenumber");

                entity.Property(e => e.Name).HasMaxLength(250);

                entity.Property(e => e.Pdfbillfullpath)
                    .HasMaxLength(500)
                    .HasColumnName("PDFBILLFULLPATH");

                entity.Property(e => e.Pdfgenerated).HasColumnName("PDFGenerated");

                entity.Property(e => e.Qrdata)
                    .HasMaxLength(200)
                    .HasColumnName("QRDATA");

                entity.Property(e => e.Qrid)
                    .HasMaxLength(100)
                    .HasColumnName("QRID");

                entity.Property(e => e.Qrimage)
                    .HasMaxLength(2500)
                    .HasColumnName("QRImage");

                entity.Property(e => e.Qrname)
                    .HasMaxLength(50)
                    .HasColumnName("QRNAME");

                entity.Property(e => e.Qrorderid)
                    .HasMaxLength(200)
                    .HasColumnName("QRorderid");

                entity.Property(e => e.Qrpath)
                    .HasMaxLength(200)
                    .HasColumnName("QRPATH");

                entity.Property(e => e.Remarks).HasMaxLength(500);

                entity.Property(e => e.Status).HasMaxLength(10);

                entity.Property(e => e.Totaloutstanding).HasColumnName("totaloutstanding");

                entity.Property(e => e.Totaloutstandingwithlatefine).HasColumnName("TOTALOUTSTANDINGWITHLATEFINE");

                entity.Property(e => e.Totaloutstandingwithlatefine2).HasColumnName("TOTALOUTSTANDINGWITHLATEFINE2");

                entity.Property(e => e.Userid)
                    .HasMaxLength(12)
                    .HasColumnName("userid");

                entity.Property(e => e.Username)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("username");

                entity.Property(e => e.Whatsappnumber)
                    .HasMaxLength(15)
                    .HasColumnName("whatsappnumber");
            });

            modelBuilder.Entity<MailQueueArchive>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("MailQueueArchive");

                entity.Property(e => e.BillDate).HasColumnType("datetime");

                entity.Property(e => e.BillFileUrlName)
                    .HasMaxLength(500)
                    .HasColumnName("BILL_FILE_URL_NAME");

                entity.Property(e => e.BillFileUrlNameTemp)
                    .HasMaxLength(500)
                    .HasColumnName("BILL_FILE_URL_NAME_TEMP");

                entity.Property(e => e.BillNumber).HasMaxLength(50);

                entity.Property(e => e.Billcycleid).HasColumnName("billcycleid");

                entity.Property(e => e.Billenddate)
                    .HasColumnType("datetime")
                    .HasColumnName("billenddate");

                entity.Property(e => e.Billfilename)
                    .HasMaxLength(200)
                    .HasColumnName("BILLFILENAME");

                entity.Property(e => e.BillingMonth).HasMaxLength(50);

                entity.Property(e => e.Billplanid)
                    .HasMaxLength(50)
                    .HasColumnName("billplanid");

                entity.Property(e => e.Billstartdate).HasColumnType("datetime");

                entity.Property(e => e.CreatedTimestamp)
                    .HasColumnType("datetime")
                    .HasColumnName("createdTimestamp");

                entity.Property(e => e.DeliveryTimestamp).HasColumnType("datetime");

                entity.Property(e => e.Duedate1)
                    .HasColumnType("date")
                    .HasColumnName("DUEDATE1");

                entity.Property(e => e.Duedate2)
                    .HasColumnType("date")
                    .HasColumnName("DUEDATE2");

                entity.Property(e => e.EmailId)
                    .HasMaxLength(50)
                    .HasColumnName("EmailID");

                entity.Property(e => e.EmailSentFrom).HasMaxLength(100);

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.IsInvalidEmail).HasColumnName("isInvalidEmail");

                entity.Property(e => e.LocationCode).HasMaxLength(5);

                entity.Property(e => e.MailDeliveryStatus)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .IsFixedLength();

                entity.Property(e => e.Mobilenumber)
                    .HasMaxLength(12)
                    .IsUnicode(false)
                    .HasColumnName("mobilenumber");

                entity.Property(e => e.Name).HasMaxLength(250);

                entity.Property(e => e.Pdfbillfullpath)
                    .HasMaxLength(500)
                    .HasColumnName("PDFBILLFULLPATH");

                entity.Property(e => e.Pdfgenerated).HasColumnName("PDFGenerated");

                entity.Property(e => e.Qrdata)
                    .HasMaxLength(200)
                    .HasColumnName("QRDATA");

                entity.Property(e => e.Qrid)
                    .HasMaxLength(100)
                    .HasColumnName("QRID");

                entity.Property(e => e.Qrimage)
                    .HasMaxLength(2500)
                    .HasColumnName("QRImage");

                entity.Property(e => e.Qrname)
                    .HasMaxLength(50)
                    .HasColumnName("QRNAME");

                entity.Property(e => e.Qrorderid)
                    .HasMaxLength(200)
                    .HasColumnName("QRorderid");

                entity.Property(e => e.Qrpath)
                    .HasMaxLength(200)
                    .HasColumnName("QRPATH");

                entity.Property(e => e.Remarks).HasMaxLength(200);

                entity.Property(e => e.Status).HasMaxLength(10);

                entity.Property(e => e.Totaloutstanding).HasColumnName("totaloutstanding");

                entity.Property(e => e.Totaloutstandingwithlatefine).HasColumnName("TOTALOUTSTANDINGWITHLATEFINE");

                entity.Property(e => e.Totaloutstandingwithlatefine2).HasColumnName("TOTALOUTSTANDINGWITHLATEFINE2");

                entity.Property(e => e.Userid)
                    .HasMaxLength(12)
                    .HasColumnName("userid");

                entity.Property(e => e.Username)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("username");

                entity.Property(e => e.Whatsappnumber)
                    .HasMaxLength(15)
                    .HasColumnName("whatsappnumber");
            });

            modelBuilder.Entity<MailQueueJune2024>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("MailQueueJune2024");

                entity.Property(e => e.BillDate).HasColumnType("datetime");

                entity.Property(e => e.BillFileUrlName)
                    .HasMaxLength(500)
                    .HasColumnName("BILL_FILE_URL_NAME");

                entity.Property(e => e.BillFileUrlNameTemp)
                    .HasMaxLength(500)
                    .HasColumnName("BILL_FILE_URL_NAME_TEMP");

                entity.Property(e => e.BillNumber).HasMaxLength(50);

                entity.Property(e => e.Billcycleid).HasColumnName("billcycleid");

                entity.Property(e => e.Billenddate)
                    .HasColumnType("datetime")
                    .HasColumnName("billenddate");

                entity.Property(e => e.Billfilename)
                    .HasMaxLength(200)
                    .HasColumnName("BILLFILENAME");

                entity.Property(e => e.BillingMonth).HasMaxLength(50);

                entity.Property(e => e.Billplanid)
                    .HasMaxLength(50)
                    .HasColumnName("BILLPLANID");

                entity.Property(e => e.Billstartdate).HasColumnType("datetime");

                entity.Property(e => e.CreatedTimestamp)
                    .HasColumnType("datetime")
                    .HasColumnName("createdTimestamp");

                entity.Property(e => e.DeliveryTimestamp).HasColumnType("datetime");

                entity.Property(e => e.Duedate1)
                    .HasColumnType("date")
                    .HasColumnName("DUEDATE1");

                entity.Property(e => e.Duedate2)
                    .HasColumnType("date")
                    .HasColumnName("DUEDATE2");

                entity.Property(e => e.EmailId)
                    .HasMaxLength(50)
                    .HasColumnName("EmailID");

                entity.Property(e => e.EmailSentFrom).HasMaxLength(100);

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.IsInvalidEmail).HasColumnName("isInvalidEmail");

                entity.Property(e => e.LocationCode).HasMaxLength(5);

                entity.Property(e => e.MailDeliveryStatus)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .IsFixedLength();

                entity.Property(e => e.Mobilenumber)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("mobilenumber");

                entity.Property(e => e.Name).HasMaxLength(250);

                entity.Property(e => e.Pdfbillfullpath)
                    .HasMaxLength(500)
                    .HasColumnName("PDFBILLFULLPATH");

                entity.Property(e => e.Pdfgenerated).HasColumnName("PDFGenerated");

                entity.Property(e => e.Qrdata)
                    .HasMaxLength(200)
                    .HasColumnName("QRDATA");

                entity.Property(e => e.Qrid)
                    .HasMaxLength(100)
                    .HasColumnName("QRID");

                entity.Property(e => e.Qrimage)
                    .HasMaxLength(2500)
                    .HasColumnName("QRImage");

                entity.Property(e => e.Qrname)
                    .HasMaxLength(50)
                    .HasColumnName("QRNAME");

                entity.Property(e => e.Qrorderid)
                    .HasMaxLength(200)
                    .HasColumnName("QRorderid");

                entity.Property(e => e.Qrpath)
                    .HasMaxLength(200)
                    .HasColumnName("QRPATH");

                entity.Property(e => e.Remarks).HasMaxLength(500);

                entity.Property(e => e.Status).HasMaxLength(10);

                entity.Property(e => e.Totaloutstanding).HasColumnName("totaloutstanding");

                entity.Property(e => e.Totaloutstandingwithlatefine).HasColumnName("TOTALOUTSTANDINGWITHLATEFINE");

                entity.Property(e => e.Totaloutstandingwithlatefine2).HasColumnName("TOTALOUTSTANDINGWITHLATEFINE2");

                entity.Property(e => e.UseridNull)
                    .HasMaxLength(12)
                    .HasColumnName("userid NULL");

                entity.Property(e => e.Username)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("username");

                entity.Property(e => e.Whatsappnumber)
                    .HasMaxLength(15)
                    .HasColumnName("whatsappnumber");
            });

            modelBuilder.Entity<MailQueueTemp>(entity =>
            {
                entity.ToTable("MailQueueTEMP");

                entity.Property(e => e.Id)
                    .ValueGeneratedNever()
                    .HasColumnName("ID");

                entity.Property(e => e.BillDate).HasColumnType("datetime");

                entity.Property(e => e.BillFileUrlName)
                    .HasMaxLength(500)
                    .HasColumnName("BILL_FILE_URL_NAME");

                entity.Property(e => e.BillNumber).HasMaxLength(50);

                entity.Property(e => e.Billcycleid).HasColumnName("billcycleid");

                entity.Property(e => e.Billenddate)
                    .HasColumnType("datetime")
                    .HasColumnName("billenddate");

                entity.Property(e => e.Billfilename)
                    .HasMaxLength(200)
                    .HasColumnName("BILLFILENAME");

                entity.Property(e => e.BillingMonth).HasMaxLength(50);

                entity.Property(e => e.Billplanid)
                    .HasMaxLength(50)
                    .HasColumnName("BILLPLANID");

                entity.Property(e => e.Billstartdate).HasColumnType("datetime");

                entity.Property(e => e.CreatedTimestamp)
                    .HasColumnType("datetime")
                    .HasColumnName("createdTimestamp")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.DeliveryTimestamp).HasColumnType("datetime");

                entity.Property(e => e.EmailId)
                    .HasMaxLength(50)
                    .HasColumnName("EmailID");

                entity.Property(e => e.EmailSentFrom).HasMaxLength(100);

                entity.Property(e => e.IsInvalidEmail).HasColumnName("isInvalidEmail");

                entity.Property(e => e.LocationCode)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .IsFixedLength();

                entity.Property(e => e.MailDeliveryStatus)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasDefaultValueSql("('P')")
                    .IsFixedLength();

                entity.Property(e => e.Mobilenumber)
                    .HasMaxLength(12)
                    .IsUnicode(false)
                    .HasColumnName("mobilenumber");

                entity.Property(e => e.Name).HasMaxLength(100);

                entity.Property(e => e.Pdfbillfullpath)
                    .HasMaxLength(500)
                    .HasColumnName("PDFBILLFULLPATH");

                entity.Property(e => e.Totaloutstanding).HasColumnName("totaloutstanding");

                entity.Property(e => e.Userid)
                    .HasMaxLength(12)
                    .HasColumnName("userid");

                entity.Property(e => e.Username)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("username");
            });

            modelBuilder.Entity<MailQueueTemp1>(entity =>
            {
                entity.ToTable("MailQueueTEMP1");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.BillDate).HasColumnType("datetime");

                entity.Property(e => e.BillFileUrlName)
                    .HasMaxLength(500)
                    .HasColumnName("BILL_FILE_URL_NAME");

                entity.Property(e => e.BillNumber).HasMaxLength(50);

                entity.Property(e => e.Billcycleid).HasColumnName("billcycleid");

                entity.Property(e => e.Billenddate)
                    .HasColumnType("datetime")
                    .HasColumnName("billenddate");

                entity.Property(e => e.Billfilename)
                    .HasMaxLength(200)
                    .HasColumnName("BILLFILENAME");

                entity.Property(e => e.BillingMonth).HasMaxLength(50);

                entity.Property(e => e.Billplanid)
                    .HasMaxLength(50)
                    .HasColumnName("BILLPLANID");

                entity.Property(e => e.Billstartdate).HasColumnType("datetime");

                entity.Property(e => e.CreatedTimestamp)
                    .HasColumnType("datetime")
                    .HasColumnName("createdTimestamp");

                entity.Property(e => e.DeliveryTimestamp).HasColumnType("datetime");

                entity.Property(e => e.Duedate1)
                    .HasColumnType("date")
                    .HasColumnName("DUEDATE1");

                entity.Property(e => e.Duedate2)
                    .HasColumnType("date")
                    .HasColumnName("DUEDATE2");

                entity.Property(e => e.EmailId)
                    .HasMaxLength(50)
                    .HasColumnName("EmailID");

                entity.Property(e => e.EmailSentFrom).HasMaxLength(100);

                entity.Property(e => e.IsInvalidEmail).HasColumnName("isInvalidEmail");

                entity.Property(e => e.LocationCode).HasMaxLength(5);

                entity.Property(e => e.MailDeliveryStatus)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .IsFixedLength();

                entity.Property(e => e.Mobilenumber)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("mobilenumber");

                entity.Property(e => e.Name).HasMaxLength(250);

                entity.Property(e => e.Pdfbillfullpath)
                    .HasMaxLength(500)
                    .HasColumnName("PDFBILLFULLPATH");

                entity.Property(e => e.Pdfgenerated).HasColumnName("PDFGenerated");

                entity.Property(e => e.Qrdata)
                    .HasMaxLength(200)
                    .HasColumnName("QRDATA");

                entity.Property(e => e.Qrid)
                    .HasMaxLength(100)
                    .HasColumnName("QRID");

                entity.Property(e => e.Qrimage)
                    .HasMaxLength(2500)
                    .HasColumnName("QRImage");

                entity.Property(e => e.Qrname)
                    .HasMaxLength(50)
                    .HasColumnName("QRNAME");

                entity.Property(e => e.Qrorderid)
                    .HasMaxLength(200)
                    .HasColumnName("QRorderid");

                entity.Property(e => e.Qrpath)
                    .HasMaxLength(200)
                    .HasColumnName("QRPATH");

                entity.Property(e => e.Remarks).HasMaxLength(500);

                entity.Property(e => e.Status).HasMaxLength(10);

                entity.Property(e => e.Totaloutstanding).HasColumnName("totaloutstanding");

                entity.Property(e => e.Totaloutstandingwithlatefine).HasColumnName("TOTALOUTSTANDINGWITHLATEFINE");

                entity.Property(e => e.Totaloutstandingwithlatefine2).HasColumnName("TOTALOUTSTANDINGWITHLATEFINE2");

                entity.Property(e => e.Userid)
                    .HasMaxLength(12)
                    .HasColumnName("userid");

                entity.Property(e => e.Username)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("username");

                entity.Property(e => e.Whatsappnumber)
                    .HasMaxLength(15)
                    .HasColumnName("whatsappnumber");
            });

            modelBuilder.Entity<MailQueueTemp2>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("MailQueueTEMP2");

                entity.Property(e => e.BillDate).HasColumnType("datetime");

                entity.Property(e => e.BillFileUrlName)
                    .HasMaxLength(500)
                    .HasColumnName("BILL_FILE_URL_NAME");

                entity.Property(e => e.BillNumber).HasMaxLength(50);

                entity.Property(e => e.Billcycleid).HasColumnName("billcycleid");

                entity.Property(e => e.Billenddate)
                    .HasColumnType("datetime")
                    .HasColumnName("billenddate");

                entity.Property(e => e.Billfilename)
                    .HasMaxLength(200)
                    .HasColumnName("BILLFILENAME");

                entity.Property(e => e.BillingMonth).HasMaxLength(50);

                entity.Property(e => e.Billplanid)
                    .HasMaxLength(50)
                    .HasColumnName("BILLPLANID");

                entity.Property(e => e.Billstartdate).HasColumnType("datetime");

                entity.Property(e => e.CreatedTimestamp)
                    .HasColumnType("datetime")
                    .HasColumnName("createdTimestamp");

                entity.Property(e => e.DeliveryTimestamp).HasColumnType("datetime");

                entity.Property(e => e.Duedate1)
                    .HasColumnType("date")
                    .HasColumnName("DUEDATE1");

                entity.Property(e => e.Duedate2)
                    .HasColumnType("date")
                    .HasColumnName("DUEDATE2");

                entity.Property(e => e.EmailId)
                    .HasMaxLength(50)
                    .HasColumnName("EmailID");

                entity.Property(e => e.EmailSentFrom).HasMaxLength(100);

                entity.Property(e => e.Id)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("ID");

                entity.Property(e => e.IsInvalidEmail).HasColumnName("isInvalidEmail");

                entity.Property(e => e.LocationCode).HasMaxLength(5);

                entity.Property(e => e.MailDeliveryStatus)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .IsFixedLength();

                entity.Property(e => e.Mobilenumber)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("mobilenumber");

                entity.Property(e => e.Name).HasMaxLength(250);

                entity.Property(e => e.Pdfbillfullpath)
                    .HasMaxLength(500)
                    .HasColumnName("PDFBILLFULLPATH");

                entity.Property(e => e.Pdfgenerated).HasColumnName("PDFGenerated");

                entity.Property(e => e.Qrdata)
                    .HasMaxLength(200)
                    .HasColumnName("QRDATA");

                entity.Property(e => e.Qrid)
                    .HasMaxLength(100)
                    .HasColumnName("QRID");

                entity.Property(e => e.Qrimage)
                    .HasMaxLength(2500)
                    .HasColumnName("QRImage");

                entity.Property(e => e.Qrname)
                    .HasMaxLength(50)
                    .HasColumnName("QRNAME");

                entity.Property(e => e.Qrorderid)
                    .HasMaxLength(200)
                    .HasColumnName("QRorderid");

                entity.Property(e => e.Qrpath)
                    .HasMaxLength(200)
                    .HasColumnName("QRPATH");

                entity.Property(e => e.Remarks).HasMaxLength(500);

                entity.Property(e => e.Status).HasMaxLength(10);

                entity.Property(e => e.Totaloutstanding).HasColumnName("totaloutstanding");

                entity.Property(e => e.Totaloutstandingwithlatefine).HasColumnName("TOTALOUTSTANDINGWITHLATEFINE");

                entity.Property(e => e.Totaloutstandingwithlatefine2).HasColumnName("TOTALOUTSTANDINGWITHLATEFINE2");

                entity.Property(e => e.Userid)
                    .HasMaxLength(12)
                    .HasColumnName("userid");

                entity.Property(e => e.Username)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("username");

                entity.Property(e => e.Whatsappnumber)
                    .HasMaxLength(15)
                    .HasColumnName("whatsappnumber");
            });

            modelBuilder.Entity<MonthlyMobileAppTransaction>(entity =>
            {
                entity.ToTable("MonthlyMobileAppTransaction");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.AccountNumber).HasMaxLength(50);

                entity.Property(e => e.Amount).HasColumnType("decimal(18, 0)");

                entity.Property(e => e.BankTxnid)
                    .HasMaxLength(200)
                    .HasColumnName("BankTXNID");

                entity.Property(e => e.EmailId).HasMaxLength(100);

                entity.Property(e => e.MobileNumber).HasMaxLength(50);

                entity.Property(e => e.Orderid).HasMaxLength(200);

                entity.Property(e => e.PaymentMode).HasMaxLength(50);

                entity.Property(e => e.Signature).HasMaxLength(300);

                entity.Property(e => e.Status).HasMaxLength(50);

                entity.Property(e => e.TransactionDate).HasColumnType("datetime");

                entity.Property(e => e.TxnToken).HasMaxLength(100);

                entity.Property(e => e.UserName).HasMaxLength(150);
            });

            modelBuilder.Entity<Onlinepaymentclientdetail>(entity =>
            {
                entity.ToTable("ONLINEPAYMENTCLIENTDETAILS");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.AccountNumber)
                    .HasMaxLength(15)
                    .IsUnicode(false);

                entity.Property(e => e.Amount)
                    .HasColumnType("money")
                    .HasColumnName("amount");

                entity.Property(e => e.BillingAddress).HasMaxLength(500);

                entity.Property(e => e.EmailId)
                    .HasMaxLength(100)
                    .HasColumnName("EmailID");

                entity.Property(e => e.FirstName).HasMaxLength(200);

                entity.Property(e => e.HashGenerated)
                    .HasMaxLength(500)
                    .HasColumnName("hashGenerated");

                entity.Property(e => e.LastName).HasMaxLength(50);

                entity.Property(e => e.PaymentGateway).HasMaxLength(50);

                entity.Property(e => e.PaymentStatus)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasDefaultValueSql("('INITIATED')")
                    .HasComment("column values can be like INITIATED, FAILED, PROCESSED.");

                entity.Property(e => e.PhoneNumber)
                    .HasMaxLength(12)
                    .IsUnicode(false);

                entity.Property(e => e.SubmittedTimestamp)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.TransactionId)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("TransactionID");

                entity.Property(e => e.UpdatedTimeStamp).HasColumnType("datetime");

                entity.Property(e => e.Username)
                    .HasMaxLength(30)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<Onlinepaymentclientdetails2>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("ONLINEPAYMENTCLIENTDETAILS2");

                entity.Property(e => e.AccountNumber)
                    .HasMaxLength(15)
                    .IsUnicode(false);

                entity.Property(e => e.Amount)
                    .HasColumnType("money")
                    .HasColumnName("amount");

                entity.Property(e => e.BillingAddress).HasMaxLength(500);

                entity.Property(e => e.EmailId)
                    .HasMaxLength(100)
                    .HasColumnName("EmailID");

                entity.Property(e => e.FirstName).HasMaxLength(50);

                entity.Property(e => e.HashGenerated)
                    .HasMaxLength(500)
                    .HasColumnName("hashGenerated");

                entity.Property(e => e.Id)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("ID");

                entity.Property(e => e.LastName).HasMaxLength(50);

                entity.Property(e => e.PaymentGateway).HasMaxLength(50);

                entity.Property(e => e.PaymentStatus)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasDefaultValueSql("('INITIATED')")
                    .HasComment("column values can be like INITIATED, FAILED, PROCESSED.");

                entity.Property(e => e.PhoneNumber)
                    .HasMaxLength(12)
                    .IsUnicode(false);

                entity.Property(e => e.SubmittedTimestamp).HasColumnType("datetime");

                entity.Property(e => e.TransactionId)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("TransactionID");

                entity.Property(e => e.UpdatedTimeStamp).HasColumnType("datetime");

                entity.Property(e => e.Username)
                    .HasMaxLength(30)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<Onlinepaymentclientdetails3>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("ONLINEPAYMENTCLIENTDETAILS3");

                entity.Property(e => e.AccountNumber)
                    .HasMaxLength(15)
                    .IsUnicode(false);

                entity.Property(e => e.Amount)
                    .HasColumnType("money")
                    .HasColumnName("amount");

                entity.Property(e => e.BillingAddress).HasMaxLength(500);

                entity.Property(e => e.EmailId)
                    .HasMaxLength(100)
                    .HasColumnName("EmailID");

                entity.Property(e => e.FirstName).HasMaxLength(50);

                entity.Property(e => e.HashGenerated)
                    .HasMaxLength(500)
                    .HasColumnName("hashGenerated");

                entity.Property(e => e.Id)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("ID");

                entity.Property(e => e.LastName).HasMaxLength(50);

                entity.Property(e => e.PaymentStatus)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.PhoneNumber)
                    .HasMaxLength(12)
                    .IsUnicode(false);

                entity.Property(e => e.Qrdata)
                    .HasMaxLength(200)
                    .HasColumnName("QRDATA");

                entity.Property(e => e.Qrid)
                    .HasMaxLength(100)
                    .HasColumnName("QRID");

                entity.Property(e => e.Qrimage)
                    .HasMaxLength(500)
                    .HasColumnName("QRImage");

                entity.Property(e => e.Status).HasMaxLength(10);

                entity.Property(e => e.SubmittedTimestamp).HasColumnType("datetime");

                entity.Property(e => e.TransactionId)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("TransactionID");

                entity.Property(e => e.UpdatedTimeStamp).HasColumnType("datetime");

                entity.Property(e => e.Username)
                    .HasMaxLength(30)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<Onlinepaymentclientdetails4>(entity =>
            {
                entity.ToTable("ONLINEPAYMENTCLIENTDETAILS4");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.AccountNumber)
                    .HasMaxLength(15)
                    .IsUnicode(false);

                entity.Property(e => e.Amount)
                    .HasColumnType("money")
                    .HasColumnName("amount");

                entity.Property(e => e.BillingAddress).HasMaxLength(500);

                entity.Property(e => e.EmailId)
                    .HasMaxLength(100)
                    .HasColumnName("EmailID");

                entity.Property(e => e.FirstName).HasMaxLength(200);

                entity.Property(e => e.HashGenerated)
                    .HasMaxLength(500)
                    .HasColumnName("hashGenerated");

                entity.Property(e => e.LastName).HasMaxLength(50);

                entity.Property(e => e.PaymentGateway).HasMaxLength(50);

                entity.Property(e => e.PaymentStatus)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.PhoneNumber)
                    .HasMaxLength(12)
                    .IsUnicode(false);

                entity.Property(e => e.SubmittedTimestamp).HasColumnType("datetime");

                entity.Property(e => e.TransactionId)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("TransactionID");

                entity.Property(e => e.UpdatedTimeStamp).HasColumnType("datetime");

                entity.Property(e => e.Username)
                    .HasMaxLength(30)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<Onlineqrpayment>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("onlineqrpayment");

                entity.Property(e => e.Orderid)
                    .HasMaxLength(50)
                    .HasColumnName("orderid");

                entity.Property(e => e.Txnstatus)
                    .HasMaxLength(50)
                    .HasColumnName("txnstatus");
            });

            modelBuilder.Entity<Onlineqrpaymentclientdetail>(entity =>
            {
                entity.ToTable("ONLINEQRPAYMENTCLIENTDETAILS");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.AccountNumber)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.Amount)
                    .HasColumnType("money")
                    .HasColumnName("amount");

                entity.Property(e => e.EmailId)
                    .HasMaxLength(100)
                    .HasColumnName("EmailID");

                entity.Property(e => e.FirstName).HasMaxLength(200);

                entity.Property(e => e.HashGenerated)
                    .HasMaxLength(500)
                    .HasColumnName("hashGenerated");

                entity.Property(e => e.LastName).HasMaxLength(50);

                entity.Property(e => e.PaymentGateway).HasMaxLength(50);

                entity.Property(e => e.PaymentStatus)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.Paymentdate)
                    .HasColumnType("datetime")
                    .HasColumnName("paymentdate");

                entity.Property(e => e.Paymode)
                    .HasMaxLength(20)
                    .HasColumnName("PAYMODE");

                entity.Property(e => e.PhoneNumber)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.Qrdata)
                    .HasMaxLength(200)
                    .HasColumnName("QRDATA");

                entity.Property(e => e.Qrorderid)
                    .HasMaxLength(200)
                    .HasColumnName("QRORDERID");

                entity.Property(e => e.QrtransactionId)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("QRTransactionID");

                entity.Property(e => e.Responsecode)
                    .HasMaxLength(200)
                    .HasColumnName("RESPONSECODE");

                entity.Property(e => e.Responsemsg)
                    .HasMaxLength(200)
                    .HasColumnName("RESPONSEMSG");

                entity.Property(e => e.SubmittedTimestamp)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.UpdatedTimeStamp).HasColumnType("datetime");

                entity.Property(e => e.Username)
                    .HasMaxLength(30)
                    .IsUnicode(false);

                entity.Property(e => e.Whatsappnumber)
                    .HasMaxLength(15)
                    .HasColumnName("whatsappnumber");
            });

            modelBuilder.Entity<Onlineqrpaymentclientdetails1>(entity =>
            {
                entity.ToTable("ONLINEQRPAYMENTCLIENTDETAILS1");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.AccountNumber).HasMaxLength(50);

                entity.Property(e => e.Amount).HasColumnName("amount");

                entity.Property(e => e.EmailId)
                    .HasMaxLength(50)
                    .HasColumnName("EmailID");

                entity.Property(e => e.FirstName).HasMaxLength(50);

                entity.Property(e => e.HashGenerated)
                    .HasMaxLength(150)
                    .HasColumnName("hashGenerated");

                entity.Property(e => e.LastName).HasMaxLength(50);

                entity.Property(e => e.PaymentStatus).HasMaxLength(50);

                entity.Property(e => e.Paymentdate)
                    .HasMaxLength(50)
                    .HasColumnName("paymentdate");

                entity.Property(e => e.Paymode)
                    .HasMaxLength(50)
                    .HasColumnName("PAYMODE");

                entity.Property(e => e.Qrdata)
                    .HasMaxLength(50)
                    .HasColumnName("QRDATA");

                entity.Property(e => e.Qrorderid)
                    .HasMaxLength(50)
                    .HasColumnName("QRORDERID");

                entity.Property(e => e.QrtransactionId)
                    .HasMaxLength(50)
                    .HasColumnName("QRTransactionID");

                entity.Property(e => e.Responsecode).HasColumnName("RESPONSECODE");

                entity.Property(e => e.Responsemsg)
                    .HasMaxLength(50)
                    .HasColumnName("RESPONSEMSG");

                entity.Property(e => e.SubmittedTimestamp).HasMaxLength(50);

                entity.Property(e => e.UpdatedTimeStamp).HasMaxLength(50);

                entity.Property(e => e.Username).HasMaxLength(50);

                entity.Property(e => e.Whatsappnumber).HasColumnName("whatsappnumber");
            });

            modelBuilder.Entity<Onlineqrpaymentclientdetails2>(entity =>
            {
                entity.ToTable("ONLINEQRPAYMENTCLIENTDETAILS2");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.AccountNumber)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.Amount)
                    .HasColumnType("money")
                    .HasColumnName("amount");

                entity.Property(e => e.EmailId)
                    .HasMaxLength(100)
                    .HasColumnName("EmailID");

                entity.Property(e => e.FirstName).HasMaxLength(200);

                entity.Property(e => e.HashGenerated)
                    .HasMaxLength(500)
                    .HasColumnName("hashGenerated");

                entity.Property(e => e.LastName).HasMaxLength(50);

                entity.Property(e => e.PaymentStatus)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.Paymentdate)
                    .HasColumnType("datetime")
                    .HasColumnName("paymentdate");

                entity.Property(e => e.Paymode)
                    .HasMaxLength(20)
                    .HasColumnName("PAYMODE");

                entity.Property(e => e.PhoneNumber)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.Qrdata)
                    .HasMaxLength(200)
                    .HasColumnName("QRDATA");

                entity.Property(e => e.Qrorderid)
                    .HasMaxLength(200)
                    .HasColumnName("QRORDERID");

                entity.Property(e => e.QrtransactionId)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("QRTransactionID");

                entity.Property(e => e.Responsecode)
                    .HasMaxLength(200)
                    .HasColumnName("RESPONSECODE");

                entity.Property(e => e.Responsemsg)
                    .HasMaxLength(200)
                    .HasColumnName("RESPONSEMSG");

                entity.Property(e => e.SubmittedTimestamp)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.UpdatedTimeStamp).HasColumnType("datetime");

                entity.Property(e => e.Username)
                    .HasMaxLength(30)
                    .IsUnicode(false);

                entity.Property(e => e.Whatsappnumber)
                    .HasMaxLength(15)
                    .HasColumnName("whatsappnumber");
            });

            modelBuilder.Entity<Onlineqrpaymentclientdetails3>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("ONLINEQRPAYMENTCLIENTDETAILS3");

                entity.Property(e => e.AccountNumber).HasMaxLength(50);

                entity.Property(e => e.Amount).HasColumnName("amount");

                entity.Property(e => e.Column21)
                    .HasMaxLength(500)
                    .HasColumnName("column21");

                entity.Property(e => e.EmailId)
                    .HasMaxLength(50)
                    .HasColumnName("EmailID");

                entity.Property(e => e.FirstName).HasMaxLength(50);

                entity.Property(e => e.HashGenerated)
                    .HasMaxLength(150)
                    .HasColumnName("hashGenerated");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.LastName).HasMaxLength(50);

                entity.Property(e => e.PaymentStatus).HasMaxLength(50);

                entity.Property(e => e.Paymentdate).HasColumnName("paymentdate");

                entity.Property(e => e.Paymode)
                    .HasMaxLength(50)
                    .HasColumnName("PAYMODE");

                entity.Property(e => e.Qrdata)
                    .HasMaxLength(50)
                    .HasColumnName("QRDATA");

                entity.Property(e => e.Qrorderid)
                    .HasMaxLength(50)
                    .HasColumnName("QRORDERID");

                entity.Property(e => e.QrtransactionId)
                    .HasMaxLength(50)
                    .HasColumnName("QRTransactionID");

                entity.Property(e => e.Responsecode).HasColumnName("RESPONSECODE");

                entity.Property(e => e.Responsemsg)
                    .HasMaxLength(50)
                    .HasColumnName("RESPONSEMSG");

                entity.Property(e => e.UpdatedTimeStamp).HasMaxLength(450);

                entity.Property(e => e.Username).HasMaxLength(50);

                entity.Property(e => e.Whatsappnumber).HasColumnName("whatsappnumber");
            });

            modelBuilder.Entity<PayTmresponseLog>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("PayTMResponseLogs");

                entity.Property(e => e.Createdon)
                    .HasColumnType("datetime")
                    .HasColumnName("createdon")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.Id)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("id");

                entity.Property(e => e.ResponseLog)
                    .HasMaxLength(2000)
                    .HasColumnName("responseLog");
            });

            modelBuilder.Entity<PayU>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("PayU");

                entity.Property(e => e.Amount).HasMaxLength(255);

                entity.Property(e => e.BankName)
                    .HasMaxLength(255)
                    .HasColumnName("Bank Name");

                entity.Property(e => e.CustomerName)
                    .HasMaxLength(255)
                    .HasColumnName("Customer Name");

                entity.Property(e => e.Date).HasMaxLength(255);

                entity.Property(e => e.PayUId)
                    .HasMaxLength(255)
                    .HasColumnName("PayU ID");

                entity.Property(e => e.Status).HasMaxLength(255);

                entity.Property(e => e.TransactionId)
                    .HasMaxLength(255)
                    .HasColumnName("Transaction ID");

                entity.Property(e => e.Udf1)
                    .HasMaxLength(255)
                    .HasColumnName("UDF 1");
            });

            modelBuilder.Entity<PayUtransaction>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("PayUTransactions");

                entity.Property(e => e.Amount).HasColumnType("money");

                entity.Property(e => e.BankName).HasMaxLength(200);

                entity.Property(e => e.CustomerName).HasMaxLength(50);

                entity.Property(e => e.PayUid)
                    .HasMaxLength(50)
                    .HasColumnName("PayUID");

                entity.Property(e => e.PayUtransactionId)
                    .HasMaxLength(200)
                    .HasColumnName("PayUTransactionID");

                entity.Property(e => e.Status).HasMaxLength(50);

                entity.Property(e => e.TransactionDateTime).HasColumnType("datetime");

                entity.Property(e => e.UserId)
                    .HasMaxLength(50)
                    .HasColumnName("UserID");
            });

            modelBuilder.Entity<PaytmMobileAppLog>(entity =>
            {
                entity.Property(e => e.Identifier).HasMaxLength(500);

                entity.Property(e => e.TimeStamp).HasColumnType("datetime");
            });

            modelBuilder.Entity<PaytmTransactionDetailsMobileApp>(entity =>
            {
                entity.ToTable("PaytmTransactionDetailsMobileAPP");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.AccountNumber).HasMaxLength(50);

                entity.Property(e => e.Amount).HasColumnType("decimal(18, 0)");

                entity.Property(e => e.BankTxnid)
                    .HasMaxLength(200)
                    .HasColumnName("BankTXNID");

                entity.Property(e => e.BillMonth).HasMaxLength(10);

                entity.Property(e => e.EmailId).HasMaxLength(100);

                entity.Property(e => e.MobileNumber).HasMaxLength(50);

                entity.Property(e => e.Orderid).HasMaxLength(200);

                entity.Property(e => e.PaymentGateway).HasMaxLength(50);

                entity.Property(e => e.PaymentMode).HasMaxLength(50);

                entity.Property(e => e.RefundAmount).HasColumnType("decimal(18, 0)");

                entity.Property(e => e.Remarks).HasMaxLength(1000);

                entity.Property(e => e.ResultCode).HasMaxLength(20);

                entity.Property(e => e.Signature).HasMaxLength(300);

                entity.Property(e => e.Status).HasMaxLength(50);

                entity.Property(e => e.TransactionDate).HasColumnType("datetime");

                entity.Property(e => e.TxnToken).HasMaxLength(100);

                entity.Property(e => e.UserName).HasMaxLength(150);
            });

            modelBuilder.Entity<Timetest>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("timetest");

                entity.Property(e => e.Timetest1)
                    .HasColumnType("datetime")
                    .HasColumnName("timetest");
            });

            modelBuilder.Entity<Tmpemailcampaign>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("tmpemailcampaign");

                entity.Property(e => e.Deliverytimestamp)
                    .HasColumnType("datetime")
                    .HasColumnName("deliverytimestamp");

                entity.Property(e => e.Emailid)
                    .HasMaxLength(200)
                    .HasColumnName("EMAILID");

                entity.Property(e => e.Emailsentfrom)
                    .HasMaxLength(50)
                    .HasColumnName("emailsentfrom");

                entity.Property(e => e.Id)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("ID");

                entity.Property(e => e.Isinvalidemail)
                    .HasMaxLength(10)
                    .HasColumnName("isinvalidemail");

                entity.Property(e => e.Maildeliverystatus)
                    .HasMaxLength(2)
                    .HasColumnName("maildeliverystatus");

                entity.Property(e => e.Name)
                    .HasMaxLength(200)
                    .HasColumnName("NAME");

                entity.Property(e => e.Userid)
                    .HasMaxLength(20)
                    .HasColumnName("USERID");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
