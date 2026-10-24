using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Zamzam.Domain.V2.Entites;
using Zamzam.EF.Configurations.Common;

namespace Zamzam.EF.Configurations.V2;

public class GovernorateConfiguration : IEntityTypeConfiguration<Governorate>, IV2Configuration
{
    public void Configure(EntityTypeBuilder<Governorate> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.ArabicName)
            .HasMaxLength(15);

        builder.Property(x => x.EnglishName)
            .HasMaxLength(15)
            .IsRequired(false);

        builder.Property(x => x.Capital)
            .HasMaxLength(15)
            .IsRequired(false);

        builder.Property(x => x.Location)
            .HasMaxLength(250)
            .IsRequired(false);

        builder.Property(x => x.Area)
            .HasPrecision(9, 2);

        //        builder.HasData(
        //            new Governorate() { CustomerInstallmentId = 1, ArabicName = "القاهرة", EnglishName = "Cairo", Capital = "القاهرة", Area = 3_085.12M, Population = 10_044_894, Location = "https://maps.app.goo.gl/iRDtQD2VrQG1e67GA" },
        //            new Governorate() { CustomerInstallmentId = 2, ArabicName = "الجيزة", EnglishName = "Giza", Capital = "الجيزة", Area = 13_184M, Population = 9_250_791, Location = "https://maps.app.goo.gl/jgC1gdCkHPXk95jX8" },
        //            new Governorate() { CustomerInstallmentId = 3, ArabicName = "الشرقية", EnglishName = "Sharkia", Capital = "الزقازيق", Area = 4_911M, Population = 7_682_770, Location = "https://maps.app.goo.gl/424PEhPBELQB2Ggw7" },
        //            new Governorate() { CustomerInstallmentId = 4, ArabicName = "الدقهلية", EnglishName = "Dakahlia", Capital = "المنصورة", Area = 3_538.23M, Population = 6_889_962, Location = "https://maps.app.goo.gl/CEJkMurFBK4zBX3U6" },
        //            new Governorate() { CustomerInstallmentId = 5, ArabicName = "الإسماعلية", EnglishName = "Ismailia", Capital = "الإسماعلية", Area = 5_066.97M, Population = 1_408_847, Location = "https://maps.app.goo.gl/e1coPfNUnhoVEwFr5" },
        //            new Governorate() { CustomerInstallmentId = 6, ArabicName = "البحيرة", EnglishName = "Beheira", Capital = "دمنهور", Area = 9_826M, Population = 6_676_858, Location = "https://maps.app.goo.gl/rsZcMGSUksgqrV886" },
        //            new Governorate() { CustomerInstallmentId = 7, ArabicName = "المنيا", EnglishName = "Minya", Capital = "المنيا", Area = 32_279M, Population = 6_077_791, Location = "https://maps.app.goo.gl/rdJJaRftp3stQ5Jd9" },
        //            new Governorate() { CustomerInstallmentId = 8, ArabicName = "القليوبية", EnglishName = "Qaliubiya", Capital = "بنها", Area = 1_124.28M, Population = 5_982_567, Location = "https://maps.app.goo.gl/BJ7Lqf17ehxc9TjDA" },
        //            new Governorate() { CustomerInstallmentId = 9, ArabicName = "سوهاج", EnglishName = "Sohag", Capital = "سوهاج", Area = 11_022M, Population = 5_486_409, Location = "https://maps.app.goo.gl/BsFQ4CQfCgmMSbE2A" },
        //            new Governorate() { CustomerInstallmentId = 10, ArabicName = "الأسكندرية", EnglishName = "Alexandria", Capital = "الأسكندرية", Area = 2_299.97M, Population = 5_441_866, Location = "https://maps.app.goo.gl/8V7KNrZTxbyjhJc8A" },
        //            new Governorate() { CustomerInstallmentId = 11, ArabicName = "الغربية", EnglishName = "Gharbiya", Capital = "طنطا", Area = 1_942.34M, Population = 5_309_440, Location = "https://maps.app.goo.gl/FKCjwdKkEv3z6rU8A" },
        //            new Governorate() { CustomerInstallmentId = 13, ArabicName = "اسيوط", EnglishName = "Assiut", Capital = "اسيوط", Area = 25_926M, Population = 4_847_735, Location = "https://maps.app.goo.gl/RNAfwUVD7W6663tA7" },
        //            new Governorate() { CustomerInstallmentId = 14, ArabicName = "المنوفية", EnglishName = "Menofia", Capital = "شبين الكوم", Area = 2_499M, Population = 4_604_599, Location = "https://maps.app.goo.gl/EEnDd8WpLDWgHhVA8" },
        //            new Governorate() { CustomerInstallmentId = 15, ArabicName = "الفيوم", EnglishName = "Fayoum", Capital = "الفيوم", Area = 6_068M, Population = 3_928_020, Location = "https://maps.app.goo.gl/z9okQADXfXuypwgf7" },
        //            new Governorate() { CustomerInstallmentId = 16, ArabicName = "كفر الشيخ", EnglishName = "Kafr Al sheikh", Capital = "كفر الشيخ", Area = 3_466.69M, Population = 3_620_887, Location = "https://maps.app.goo.gl/PX1ymTV7dQwNLsTD7" },
        //            new Governorate() { CustomerInstallmentId = 17, ArabicName = "قنا", EnglishName = "Qena", Capital = "قنا", Area = 10_798M, Population = 3_492_867, Location = "https://maps.app.goo.gl/72b6GPDDJcAQ12gFA" },
        //            new Governorate() { CustomerInstallmentId = 18, ArabicName = "بني سويف", EnglishName = "Bani Suef", Capital = "بني سويف", Area = 10_954M, Population = 3_455_733, Location = "https://maps.app.goo.gl/r4o5X8o5cyiGrFC99" },
        //            new Governorate() { CustomerInstallmentId = 19, ArabicName = "اسوان", EnglishName = "Aswan", Capital = "اسوان", Area = 62_726M, Population = 1_600_210, Location = "https://maps.app.goo.gl/RYApagJb1hESTx6J7" },
        //            new Governorate() { CustomerInstallmentId = 20, ArabicName = "دمياط", EnglishName = "Damietta", Capital = "دمياط", Area = 910.26M, Population = 1_585_253, Location = "https://maps.app.goo.gl/JyLTHyE31fQa5mdG6" },
        //            new Governorate() { CustomerInstallmentId = 21, ArabicName = "الأقصر", EnglishName = "Luxor", Capital = "الأقصر", Area = 2_409.68M, Population = 1_352_818, Location = "https://maps.app.goo.gl/e1coPfNUnhoVEwFr5" },
        //            new Governorate() { CustomerInstallmentId = 23, ArabicName = "بورسعيد", EnglishName = "Port Said", Capital = "بورسعيد", Area = 1_344.96M, Population = 780_515, Location = "https://maps.app.goo.gl/YsYU4hkCp7CHTgMA9" },
        //            new Governorate() { CustomerInstallmentId = 24, ArabicName = "السويس", EnglishName = "Suez", Capital = "السويس", Area = 9_002.21M, Population = 773_840, Location = "https://maps.app.goo.gl/mmeXJ3f1FkiMMXnS7" },
        //            new Governorate() { CustomerInstallmentId = 25, ArabicName = "مطروح", EnglishName = "Matrouh", Capital = "مرسى مطروح", Area = 166_564M, Population = 511_545, Location = "https://maps.app.goo.gl/Tw8wZDKjr8vTWnzD7" },
        //            new Governorate() { CustomerInstallmentId = 26, ArabicName = "شمال سيناء", EnglishName = "North Sinai", Capital = "العريش", Area = 28_992M, Population = 492_555, Location = "https://maps.app.goo.gl/NbvknJuw6wiMSd8w6" },
        //            new Governorate() { CustomerInstallmentId = 27, ArabicName = "البحر الأحمر", EnglishName = "Red Sea", Capital = "الغردقة", Area = 119_099M, Population = 390_070, Location = "https://maps.app.goo.gl/6vF95p7BkQifWV1y8" },
        //            new Governorate() { CustomerInstallmentId = 28, ArabicName = "الوادي الجديد", EnglishName = "New Valley", Capital = "الخارجة", Area = 440_098M, Population = 259_174, Location = "https://maps.app.goo.gl/YKjTafvLdBU71HaLA" },
        //            new Governorate() { CustomerInstallmentId = 29, ArabicName = "جنوب سيناء", EnglishName = "South Sinai", Capital = "الطور", Area = 31_272M, Population = 112_672, Location = "https://maps.app.goo.gl/TrEKTzWW7oFZRVpM8" }
        //);
    }
}
