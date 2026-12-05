using Dream.Domain.V1.Entites;
using Dream.EF.Configurations.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dream.EF.Configurations.V1;

public class CityConfiguration : IEntityTypeConfiguration<City>, IV1Configuration
{
    public void Configure(EntityTypeBuilder<City> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.ArabicName)
            .HasMaxLength(20);

        builder.Property(x => x.EnglishName)
            .HasMaxLength(20)
            .IsRequired(false);

        builder.Property(x => x.Capital)
            .HasMaxLength(20)
            .IsRequired(false);

        builder.Property(x => x.Location)
            .HasMaxLength(250)
            .IsRequired(false);

        builder.Property(x => x.Area)
            .HasPrecision(9, 2);

        builder.HasOne(x => x.Governorate)
            .WithMany(x => x.Cities)
            .HasForeignKey(x => x.GovernorateId)
            .OnDelete(DeleteBehavior.Restrict);

        //    builder
        //        .HasData(
        //   new City { ProductInstallmentId = 1, ArabicName = "الزقازيق", EnglishName = "Zagazig", Area = 390M, Population = 617_826, Location = "https://maps.app.goo.gl/JB2S6J4VwtQpc9bC9", GovernorateId = 3 },
        //        new City { ProductInstallmentId = 2, ArabicName = "منيا القمح", EnglishName = "Minya Al Qamh", Area = 310.3M, Population = 573_945, Location = "https://maps.app.goo.gl/UTdXp89EoNZUvV4YA", GovernorateId = 3 },
        //        new City { ProductInstallmentId = 3, ArabicName = "بلبيس", EnglishName = "Belbeis", Area = 371.3M, Population = 587_099, Location = "https://maps.app.goo.gl/ifBfA2GhnbPCMVV16", GovernorateId = 3 },
        //        new City { ProductInstallmentId = 4, ArabicName = "مشتول السوق", EnglishName = "Mashtoul El Souq", Area = 125.1M, Population = 158_751, Location = "https://maps.app.goo.gl/AZp8hF5Pj2XSUtWH9", GovernorateId = 3 },
        //        new City { ProductInstallmentId = 5, ArabicName = "أبو حماد", EnglishName = "Abu Hammad", Area = 218.4M, Population = 344_812, Location = "https://maps.app.goo.gl/FJ9z5rSX7tc721WVA", GovernorateId = 3 },
        //        new City { ProductInstallmentId = 6, ArabicName = "ههيا", EnglishName = "Hehia", Area = 132M, Population = 318390, Location = "https://maps.app.goo.gl/s94GPZcebcUbKEor9", GovernorateId = 3 },
        //        new City { ProductInstallmentId = 7, ArabicName = "أبو كبير", EnglishName = "Abu Kabir", Area = 224M, Population = 387_483, Location = "https://maps.app.goo.gl/9fAevF5upL6T6Uuy7", GovernorateId = 3 },
        //        new City { ProductInstallmentId = 8, ArabicName = "فاقوس", EnglishName = "Faqous", Area = 485.3M, Population = 470_340, Location = "https://maps.app.goo.gl/KJDgrGFL7gqkSnw59", GovernorateId = 3 },
        //        new City { ProductInstallmentId = 9, ArabicName = "الإبراهيمية", EnglishName = "Al Ibrahimiyah", Area = 85.412M, Population = 125_016, Location = "https://maps.app.goo.gl/WZfVpM7Y6r91UoVCA", GovernorateId = 3 },
        //        new City { ProductInstallmentId = 10, ArabicName = "ديرب نجم", EnglishName = "Deirb Negm", Area = 231.9M, Population = 355_264, Location = "https://maps.app.goo.gl/xctHQETtsDFmheqe8", GovernorateId = 3 },
        //        new City { ProductInstallmentId = 11, ArabicName = "كفر صقر", EnglishName = "Kafr Saqr", Area = 176.81M, Population = 217_296, Location = "https://maps.app.goo.gl/MMjE2Kceeoxz6K3R9", GovernorateId = 3 },
        //        new City { ProductInstallmentId = 12, ArabicName = "أولاد صقر", EnglishName = "Awlad Saqr", Area = 257.72M, Population = 217_296, Location = "https://maps.app.goo.gl/pZMCKd5gA646TrsRA", GovernorateId = 3 },
        //        new City { ProductInstallmentId = 13, ArabicName = "الحسينية", EnglishName = "Husseiniya", Area = 1_558.68M, Population = 400_269, Location = "https://maps.app.goo.gl/cubmHNMKgDKHShvFA", GovernorateId = 3 },
        //        new City { ProductInstallmentId = 14, ArabicName = "المنصورة", EnglishName = "Mansoura", Area = 150M, Population = 730_943, Location = "https://maps.app.goo.gl/dJYBeRzXcooND3eVA", GovernorateId = 4 },
        //        new City { ProductInstallmentId = 15, ArabicName = "طلخا", EnglishName = "Talkha", Area = 288M, Population = 308_988, Location = "https://maps.app.goo.gl/M89DFg7vj9RaWgaYA", GovernorateId = 4 },
        //        new City { ProductInstallmentId = 16, ArabicName = "ميت غمر", EnglishName = "Mitt Ghamr", Area = 346M, Population = 512_210, Location = "https://maps.app.goo.gl/baZfcCc5kqdPLuN4A", GovernorateId = 4 },
        //        new City { ProductInstallmentId = 17, ArabicName = "دكرنس", EnglishName = "Dekernes", Area = 220M, Population = 286_011, Location = "https://maps.app.goo.gl/R6ey63xzoXqdj5B17", GovernorateId = 4 },
        //        new City { ProductInstallmentId = 18, ArabicName = "أجا", EnglishName = "Aga", Area = 315M, Population = 409_766, Location = "https://maps.app.goo.gl/qtjkhCZAqtU9RHwR9", GovernorateId = 4 },
        //        new City { ProductInstallmentId = 19, ArabicName = "منية النصر", EnglishName = "Menia El Nasr", Area = 198.2M, Population = 313_010, Location = "https://maps.app.goo.gl/cgrq47BYqHh9E5SYA", GovernorateId = 4 },
        //        new City { ProductInstallmentId = 20, ArabicName = "السنبلاوين", EnglishName = "Sinbillawin", Area = 4_557.22M, Population = 443_285, Location = "https://maps.app.goo.gl/3uUDUTNEGvNbg51v7", GovernorateId = 4 },
        //        new City { ProductInstallmentId = 21, ArabicName = "بني عبيد", EnglishName = "Bani Ubaid", Area = 150M, Population = 104_344, Location = "https://maps.app.goo.gl/WMNjxeGHb5h6h9Zf6", GovernorateId = 4 },
        //        new City { ProductInstallmentId = 22, ArabicName = "المنزلة", EnglishName = "Al Manzala", Area = 0M, Population = 264_499, Location = "https://maps.app.goo.gl/8uaH76my6BjmMfaH8", GovernorateId = 4 },
        //        new City { ProductInstallmentId = 23, ArabicName = "تمي الأمديد", EnglishName = "Tami Alamdid", Area = 0M, Population = 142_578, Location = "https://maps.app.goo.gl/6sSPATnvBLZLgDPy6", GovernorateId = 4 },
        //        new City { ProductInstallmentId = 24, ArabicName = "الجمالية", EnglishName = "aljamalia", Area = 0M, Population = 83_772, Location = "https://maps.app.goo.gl/LBAMyAHZgGvgcLuQ9", GovernorateId = 4 },
        //        new City { ProductInstallmentId = 25, ArabicName = "شربين", EnglishName = "Sherbin", Area = 0M, Population = 339_345, Location = "https://maps.app.goo.gl/7V7xwGQwx16RoWBfA", GovernorateId = 4 },
        //        new City { ProductInstallmentId = 26, ArabicName = "المطرية", EnglishName = "Mataria", Area = 0M, Population = 127_103, Location = "https://maps.app.goo.gl/u9YQYY4AgF1JeeWn6", GovernorateId = 4 },
        //        new City { ProductInstallmentId = 27, ArabicName = "بلقاس", EnglishName = "Belqas", Area = 0M, Population = 430_545, Location = "https://maps.app.goo.gl/AfqSGTX2RPCybDVy5", GovernorateId = 4 },
        //        new City { ProductInstallmentId = 28, ArabicName = "ميت سلسيل", EnglishName = "Meet Salsil", Area = 0M, Population = 62_658, Location = "https://maps.app.goo.gl/5QuKyheSfAjE1P8L6", GovernorateId = 4 },
        //        new City { ProductInstallmentId = 29, ArabicName = "جمصة", EnglishName = "Gamasa", Area = 0M, Population = 0, Location = "https://maps.app.goo.gl/t4fTQSsUNmWMk1G27", GovernorateId = 4 },
        //        new City { ProductInstallmentId = 30, ArabicName = "محلة دمنة", EnglishName = "Mahalat Damana", Area = 0M, Population = 47_932, Location = "https://maps.app.goo.gl/YPzWPwQJKLX4LTu77", GovernorateId = 4 },
        //        new City { ProductInstallmentId = 31, ArabicName = "نبروه", EnglishName = "Nabroh", Area = 0M, Population = 213_715, Location = "https://maps.app.goo.gl/TvfjNvvywSjzn8sU9", GovernorateId = 4 },
        //        new City { ProductInstallmentId = 32, ArabicName = "الإسماعيلية", EnglishName = "Ismailia", Area = 0M, Population = 0, Location = "https://maps.app.goo.gl/YXk9d94tjK6jMJ6n6", GovernorateId = 5 },
        //        new City { ProductInstallmentId = 33, ArabicName = "فايد", EnglishName = "Fayed", Area = 0M, Population = 0, Location = "https://maps.app.goo.gl/6yoUucbppA8Nm1Gs8", GovernorateId = 5 },
        //        new City { ProductInstallmentId = 34, ArabicName = "القنطرة شرق", EnglishName = "Qantara Sharq", Area = 0M, Population = 0, Location = "https://maps.app.goo.gl/yjGVn4SK2iRGry1u6", GovernorateId = 5 },
        //        new City { ProductInstallmentId = 35, ArabicName = "القنطرة غرب", EnglishName = "Qantara Gharb", Area = 0M, Population = 0, Location = "https://maps.app.goo.gl/ro3tEdRtewsSNccQ8", GovernorateId = 5 },
        //        new City { ProductInstallmentId = 36, ArabicName = "التل الكبير", EnglishName = "El Tal El Kabier", Area = 0M, Population = 0, Location = "https://maps.app.goo.gl/oYYwNQy6wmKiWfAm8", GovernorateId = 5 },
        //        new City { ProductInstallmentId = 37, ArabicName = "أبو صوير", EnglishName = "Abu Sawir", Area = 0M, Population = 0, Location = "https://maps.app.goo.gl/qBMR2GTTzZRe5ERU9", GovernorateId = 5 },
        //        new City { ProductInstallmentId = 38, ArabicName = "القصاصين", EnglishName = "Kasasien", Area = 0M, Population = 0, Location = "https://maps.app.goo.gl/C9skmbbRZ4bSWryv5", GovernorateId = 5 }
        //);
    }
    //private static readonly City[] SeedCities =
    //[
    //    new City{Id=Guid.CreateVersion7(),ArabicName="الزقازيق",EnglishName="Zagazig",Area=390M,Population=617_826 ,Location="https://maps.app.goo.gl/JB2S6J4VwtQpc9bC9",GovernorateId=3},
    //    new City{Id=Guid.CreateVersion7(),ArabicName="منيا القمح",EnglishName="Minya Al Qamh",Area=310.3M,Population=573_945,Location="https://maps.app.goo.gl/UTdXp89EoNZUvV4YA",GovernorateId=3},
    //    new City{Id=Guid.CreateVersion7(),ArabicName="بلبيس",EnglishName="Belbeis",Area=371.3M,Population=587_099,Location="https://maps.app.goo.gl/ifBfA2GhnbPCMVV16",GovernorateId=3},
    //    new City{Id=Guid.CreateVersion7(),ArabicName="مشتول السوق",EnglishName="Mashtoul El Souq",Area=125.1M,Population=158_751,Location="https://maps.app.goo.gl/AZp8hF5Pj2XSUtWH9",GovernorateId=3},
    //    new City{Id=Guid.CreateVersion7(),ArabicName="أبو حماد",EnglishName="Abu Hammad",Area=   218.4M,Population=344_812,Location="https://maps.app.goo.gl/FJ9z5rSX7tc721WVA",GovernorateId=3},
    //    new City{Id=Guid.CreateVersion7(),ArabicName="ههيا",EnglishName="Hehia",Area=132M,Population=318390,Location="https://maps.app.goo.gl/s94GPZcebcUbKEor9",GovernorateId=3},
    //    new City{Id=Guid.CreateVersion7(),ArabicName="أبو كبير",EnglishName="Abu Kabir",Area=224M,Population=387_483,Location="https://maps.app.goo.gl/9fAevF5upL6T6Uuy7",GovernorateId=3},
    //    new City{Id=Guid.CreateVersion7(),ArabicName="فاقوس",EnglishName="Faqous",Area=485.3M,Population=470_340,Location="https://maps.app.goo.gl/KJDgrGFL7gqkSnw59",GovernorateId=3},
    //    new City{Id=Guid.CreateVersion7(),ArabicName="ال Ibrahimية",EnglishName="Al Ibrahimiyah",Area=85.412M,Population=125_016,Location="https://maps.app.goo.gl/WZfVpM7Y6r91UoVCA",GovernorateId=3},
    //    new City{Id=Guid.CreateVersion7(),ArabicName="ديرب نجم",EnglishName="Deirb Negm",Area=231.9M,Population=355_264,Location="https://maps.app.goo.gl/xctHQETtsDFmheqe8",GovernorateId=3},
    //    new City{Id=Guid.CreateVersion7(),ArabicName="كفر صقر",EnglishName="Kafr Saqr",Area=176.81M,Population=217_296,Location="https://maps.app.goo.gl/MMjE2Kceeoxz6K3R9",GovernorateId=3},
    //    new City{Id=Guid.CreateVersion7(),ArabicName="أولاد صقر",EnglishName="Awlad Saqr",Area=257.72M,Population=217_296,Location="https://maps.app.goo.gl/pZMCKd5gA646TrsRA",GovernorateId=3},
    //    new City{Id=Guid.CreateVersion7(),ArabicName="الحسينية",EnglishName="Husseiniya",Area=1_558.68M,Population=400_269,Location="https://maps.app.goo.gl/cubmHNMKgDKHShvFA",GovernorateId=3},
    //    new City{Id = Guid.CreateVersion7(),ArabicName="المنصورة",EnglishName="Mansoura",Area=150M,Population=730_943,Location="https://maps.app.goo.gl/dJYBeRzXcooND3eVA",GovernorateId=4},
    //    new City{Id = Guid.CreateVersion7(),ArabicName="طلخا",EnglishName="Talkha",Area=288M,Population=308_988,Location="https://maps.app.goo.gl/M89DFg7vj9RaWgaYA",GovernorateId=4},
    //    new City{Id = Guid.CreateVersion7(),ArabicName="ميت غمر",EnglishName="Mitt Ghamr",Area=346M,Population=512_210,Location="https://maps.app.goo.gl/baZfcCc5kqdPLuN4A",GovernorateId=4},
    //    new City{Id = Guid.CreateVersion7(),ArabicName="دكرنس",EnglishName="Dekernes",Area=220M,Population=286_011,Location="https://maps.app.goo.gl/R6ey63xzoXqdj5B17",GovernorateId=4},
    //    new City{Id = Guid.CreateVersion7(),ArabicName="أجا",EnglishName="Aga",Area=315M,Population=409_766,Location="https://maps.app.goo.gl/qtjkhCZAqtU9RHwR9",GovernorateId=4},
    //    new City{Id = Guid.CreateVersion7(),ArabicName="منية النصر",EnglishName="Menia El Nasr",Area=198.2M,Population=313_010,Location="https://maps.app.goo.gl/cgrq47BYqHh9E5SYA",GovernorateId=4},
    //    new City{Id = Guid.CreateVersion7(),ArabicName="السنبلاوين",EnglishName="Sinbillawin",Area=4_557.22M,Population=443_285,Location="https://maps.app.goo.gl/3uUDUTNEGvNbg51v7",GovernorateId=4},
    //    new City{Id = Guid.CreateVersion7(),ArabicName="بني عبيد",EnglishName="Bani Ubaid",Area=150M,Population=104_344,Location="https://maps.app.goo.gl/WMNjxeGHb5h6h9Zf6",GovernorateId=4},
    //    new City{Id = Guid.CreateVersion7(),ArabicName="المنزلة",EnglishName="Al Manzala",Area=0M,Population=264_499,Location="https://maps.app.goo.gl/8uaH76my6BjmMfaH8",GovernorateId=4},
    //    new City{Id = Guid.CreateVersion7(),ArabicName="تمي الأمديد",EnglishName="Tami Alamdid",Area=0M,Population=142_578,Location="https://maps.app.goo.gl/6sSPATnvBLZLgDPy6",GovernorateId=4},
    //    new City{Id = Guid.CreateVersion7(),ArabicName="الجمالية",EnglishName="aljamalia",Area=0M,Population=83_772,Location="https://maps.app.goo.gl/LBAMyAHZgGvgcLuQ9",GovernorateId=4},
    //    new City{Id = Guid.CreateVersion7(),ArabicName="شربين",EnglishName="Sherbin",Area=0M,Population=339_345,Location="https://maps.app.goo.gl/7V7xwGQwx16RoWBfA",GovernorateId=4},
    //    new City{Id = Guid.CreateVersion7(),ArabicName="المطرية",EnglishName="Mataria",Area=0M,Population=127_103,Location="https://maps.app.goo.gl/u9YQYY4AgF1JeeWn6",GovernorateId=4},
    //    new City{Id = Guid.CreateVersion7(),ArabicName="بلقاس",EnglishName="Belqas",Area=0M,Population=430_545,Location="https://maps.app.goo.gl/AfqSGTX2RPCybDVy5",GovernorateId=4},
    //    new City{Id = Guid.CreateVersion7(),ArabicName="ميت سلسيل",EnglishName="Meet Salsil",Area=0M,Population=62_658,Location="https://maps.app.goo.gl/5QuKyheSfAjE1P8L6",GovernorateId=4},
    //    new City{Id = Guid.CreateVersion7(),ArabicName="جمصة",EnglishName="Gamasa",Area=0M,Population=0,Location="https://maps.app.goo.gl/t4fTQSsUNmWMk1G27",GovernorateId=4},
    //    new City{Id = Guid.CreateVersion7(),ArabicName="محلة دمنة",EnglishName="Mahalat Damana",Area=0M,Population=47_932,Location="https://maps.app.goo.gl/YPzWPwQJKLX4LTu77",GovernorateId=4},
    //    new City{Id = Guid.CreateVersion7(),ArabicName="نبروه",EnglishName="Nabroh",Area=0M,Population=213_715,Location="https://maps.app.goo.gl/TvfjNvvywSjzn8sU9",GovernorateId=4},
    //    new City{Id = Guid.CreateVersion7(),ArabicName="الإسماعيلية",EnglishName="Ismailia",Area=0M,Population=0,Location="https://maps.app.goo.gl/YXk9d94tjK6jMJ6n6",GovernorateId=5},
    //    new City{Id = Guid.CreateVersion7(),ArabicName="فايد",EnglishName="Fayed",Area=0M,Population=0,Location="https://maps.app.goo.gl/6yoUucbppA8Nm1Gs8",GovernorateId=5},
    //    new City{Id = Guid.CreateVersion7(),ArabicName="القنطرة شرق",EnglishName="Qantara Sharq",Area=0M,Population=0,Location="https://maps.app.goo.gl/yjGVn4SK2iRGry1u6",GovernorateId=5},
    //    new City{Id = Guid.CreateVersion7(),ArabicName="القنطرة غرب",EnglishName="Qantara Gharb",Area=0M,Population=0,Location="https://maps.app.goo.gl/ro3tEdRtewsSNccQ8",GovernorateId=5},
    //    new City{Id = Guid.CreateVersion7(),ArabicName="التل الكبير",EnglishName="El Tal El Kabier",Area=0M,Population=0,Location="https://maps.app.goo.gl/oYYwNQy6wmKiWfAm8",GovernorateId=5},
    //    new City{Id = Guid.CreateVersion7(),ArabicName="أبو صوير",EnglishName="Abu Sawir",Area=0M,Population=0,Location="https://maps.app.goo.gl/qBMR2GTTzZRe5ERU9",GovernorateId=5},
    //    new City{Id = Guid.CreateVersion7(),ArabicName="القصاصين",EnglishName="Kasasien",Area=0M,Population=0,Location="https://maps.app.goo.gl/C9skmbbRZ4bSWryv5",GovernorateId=5},
    //];
}

