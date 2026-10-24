using MediatR;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;

namespace Zamzam.Application.Features.V1.Seeding;

public record SeedingCommand() : IRequest<int>
{
    public int Id { get; set; }
}
internal class SeedingCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<SeedingCommand, int>
{
    public async Task<int> Handle(SeedingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        List<Governorate>? govs = [.. SeedGovernorates];

        await unitOfWork.Repository<Governorate>().AddRangAsync(govs);
        int saved = await unitOfWork.Save(cancellationToken);
        return saved;
    }

    private static readonly Governorate[] SeedGovernorates =
[
        new Governorate (){ArabicName="القاهرة",EnglishName="Cairo",Capital="القاهرة",Area=3_085.12M,Population=10_044_894,Location="https://maps.app.goo.gl/iRDtQD2VrQG1e67GA"},
        new Governorate (){ArabicName="الجيزة",EnglishName="Giza",Capital="الجيزة",Area=13_184M,Population=9_250_791,Location="https://maps.app.goo.gl/jgC1gdCkHPXk95jX8"},
        new Governorate (){ArabicName="الشرقية",EnglishName="Sharkia",Capital="الزقازيق",Area=4_911M,Population=7_682_770,Location="https://maps.app.goo.gl/424PEhPBELQB2Ggw7",Cities=
            [
        new City{ArabicName="الزقازيق",EnglishName="Zagazig",Area=390M,Population=617_826 ,Location="https://maps.app.goo.gl/JB2S6J4VwtQpc9bC9"},
        new City{ArabicName="منيا القمح",EnglishName="Minya Al Qamh",Area=310.3M,Population=573_945,Location="https://maps.app.goo.gl/UTdXp89EoNZUvV4YA"},
        new City{ArabicName="بلبيس",EnglishName="Belbeis",Area=371.3M,Population=587_099,Location="https://maps.app.goo.gl/ifBfA2GhnbPCMVV16"},
        new City{ArabicName="مشتول السوق",EnglishName="Mashtoul El Souq",Area=125.1M,Population=158_751,Location="https://maps.app.goo.gl/AZp8hF5Pj2XSUtWH9"},
        new City{ArabicName="أبو حماد",EnglishName="Abu Hammad",Area=   218.4M,Population=344_812,Location="https://maps.app.goo.gl/FJ9z5rSX7tc721WVA"},
        new City{ArabicName="ههيا",EnglishName="Hehia",Area=132M,Population=318390,Location="https://maps.app.goo.gl/s94GPZcebcUbKEor9"},
        new City{ArabicName="أبو كبير",EnglishName="Abu Kabir",Area=224M,Population=387_483,Location="https://maps.app.goo.gl/9fAevF5upL6T6Uuy7"},
        new City{ArabicName="فاقوس",EnglishName="Faqous",Area=485.3M,Population=470_340,Location="https://maps.app.goo.gl/KJDgrGFL7gqkSnw59"},
        new City{ArabicName="الإبراهيمية",EnglishName="Al Ibrahimiyah",Area=85.412M,Population=125_016,Location="https://maps.app.goo.gl/WZfVpM7Y6r91UoVCA"},
        new City{ArabicName="ديرب نجم",EnglishName="Deirb Negm",Area=231.9M,Population=355_264,Location="https://maps.app.goo.gl/xctHQETtsDFmheqe8"},
        new City{ArabicName="كفر صقر",EnglishName="Kafr Saqr",Area=176.81M,Population=217_296,Location="https://maps.app.goo.gl/MMjE2Kceeoxz6K3R9"},
        new City{ArabicName="أولاد صقر",EnglishName="Awlad Saqr",Area=257.72M,Population=217_296,Location="https://maps.app.goo.gl/pZMCKd5gA646TrsRA"},
        new City{ArabicName="الحسينية",EnglishName="Husseiniya",Area=1_558.68M,Population=400_269,Location="https://maps.app.goo.gl/cubmHNMKgDKHShvFA"},
            ]},
        new Governorate (){ArabicName="الدقهلية",EnglishName="Dakahlia",Capital="المنصورة",Area=3_538.23M,Population=6_889_962,Location="https://maps.app.goo.gl/CEJkMurFBK4zBX3U6",Cities=
            [
        new City{ArabicName="المنصورة",EnglishName="Mansoura",Area=150M,Population=730_943,Location="https://maps.app.goo.gl/dJYBeRzXcooND3eVA"},
        new City{ArabicName="طلخا",EnglishName="Talkha",Area=288M,Population=308_988,Location="https://maps.app.goo.gl/M89DFg7vj9RaWgaYA"},
        new City{ArabicName="ميت غمر",EnglishName="Mitt Ghamr",Area=346M,Population=512_210,Location="https://maps.app.goo.gl/baZfcCc5kqdPLuN4A"},
        new City{ArabicName="دكرنس",EnglishName="Dekernes",Area=220M,Population=286_011,Location="https://maps.app.goo.gl/R6ey63xzoXqdj5B17"},
        new City{ArabicName="أجا",EnglishName="Aga",Area=315M,Population=409_766,Location="https://maps.app.goo.gl/qtjkhCZAqtU9RHwR9"},
        new City{ArabicName="منية النصر",EnglishName="Menia El Nasr",Area=198.2M,Population=313_010,Location="https://maps.app.goo.gl/cgrq47BYqHh9E5SYA"},
        new City{ArabicName="السنبلاوين",EnglishName="Sinbillawin",Area=4_557.22M,Population=443_285,Location="https://maps.app.goo.gl/3uUDUTNEGvNbg51v7"},
        new City{ArabicName="بني عبيد",EnglishName="Bani Ubaid",Area=150M,Population=104_344,Location="https://maps.app.goo.gl/WMNjxeGHb5h6h9Zf6"},
        new City{ArabicName="المنزلة",EnglishName="Al Manzala",Area=0M,Population=264_499,Location="https://maps.app.goo.gl/8uaH76my6BjmMfaH8"},
        new City{ArabicName="تمي الأمديد",EnglishName="Tami Alamdid",Area=0M,Population=142_578,Location="https://maps.app.goo.gl/6sSPATnvBLZLgDPy6"},
        new City{ArabicName="الجمالية",EnglishName="aljamalia",Area=0M,Population=83_772,Location="https://maps.app.goo.gl/LBAMyAHZgGvgcLuQ9"},
        new City{ArabicName="شربين",EnglishName="Sherbin",Area=0M,Population=339_345,Location="https://maps.app.goo.gl/7V7xwGQwx16RoWBfA"},
        new City{ArabicName="المطرية",EnglishName="Mataria",Area=0M,Population=127_103,Location="https://maps.app.goo.gl/u9YQYY4AgF1JeeWn6"},
        new City{ArabicName="بلقاس",EnglishName="Belqas",Area=0M,Population=430_545,Location="https://maps.app.goo.gl/AfqSGTX2RPCybDVy5"},
        new City{ArabicName="ميت سلسيل",EnglishName="Meet Salsil",Area=0M,Population=62_658,Location="https://maps.app.goo.gl/5QuKyheSfAjE1P8L6"},
        new City{ArabicName="جمصة",EnglishName="Gamasa",Area=0M,Population=0,Location="https://maps.app.goo.gl/t4fTQSsUNmWMk1G27"},
        new City{ArabicName="محلة دمنة",EnglishName="Mahalat Damana",Area=0M,Population=47_932,Location="https://maps.app.goo.gl/YPzWPwQJKLX4LTu77"},
        new City{ArabicName="نبروه",EnglishName="Nabroh",Area=0M,Population=213_715,Location="https://maps.app.goo.gl/TvfjNvvywSjzn8sU9"},
            ]},
        new Governorate (){ArabicName="الإسماعلية",EnglishName="Ismailia",Capital="الإسماعلية",Area=5_066.97M,Population=1_408_847,Location="https://maps.app.goo.gl/e1coPfNUnhoVEwFr5",Cities=
            [
                    new City{ArabicName="الإسماعيلية",EnglishName="Ismailia",Area=0M,Population=0,Location="https://maps.app.goo.gl/YXk9d94tjK6jMJ6n6"},
        new City{ArabicName="فايد",EnglishName="Fayed",Area=0M,Population=0,Location="https://maps.app.goo.gl/6yoUucbppA8Nm1Gs8"},
        new City{ArabicName="القنطرة شرق",EnglishName="Qantara Sharq",Area=0M,Population=0,Location="https://maps.app.goo.gl/yjGVn4SK2iRGry1u6"},
        new City{ArabicName="القنطرة غرب",EnglishName="Qantara Gharb",Area=0M,Population=0,Location="https://maps.app.goo.gl/ro3tEdRtewsSNccQ8"},
        new City{ArabicName="التل الكبير",EnglishName="El Tal El Kabier",Area=0M,Population=0,Location="https://maps.app.goo.gl/oYYwNQy6wmKiWfAm8"},
        new City{ArabicName="أبو صوير",EnglishName="Abu Sawir",Area=0M,Population=0,Location="https://maps.app.goo.gl/qBMR2GTTzZRe5ERU9"},
        new City{ArabicName="القصاصين",EnglishName="Kasasien",Area=0M,Population=0,Location="https://maps.app.goo.gl/C9skmbbRZ4bSWryv5"},

            ]},
        new Governorate (){ArabicName="البحيرة",EnglishName="Beheira",Capital="دمنهور",Area=9_826M,Population=6_676_858,Location="https://maps.app.goo.gl/rsZcMGSUksgqrV886"},
        new Governorate (){ArabicName="المنيا",EnglishName="Minya",Capital="المنيا",Area=32_279M,Population=6_077_791,Location="https://maps.app.goo.gl/rdJJaRftp3stQ5Jd9"},
        new Governorate (){ArabicName="القليوبية",EnglishName="Qaliubiya",Capital="بنها",Area=1_124.28M,Population=5_982_567,Location="https://maps.app.goo.gl/BJ7Lqf17ehxc9TjDA"},
        new Governorate (){ArabicName="سوهاج",EnglishName="Sohag",Capital="سوهاج",Area=11_022M,Population=5_486_409,Location="https://maps.app.goo.gl/BsFQ4CQfCgmMSbE2A"},
        new Governorate (){ArabicName="الأسكندرية",EnglishName="Alexandria",Capital="الأسكندرية",Area=2_299.97M,Population=5_441_866,Location="https://maps.app.goo.gl/8V7KNrZTxbyjhJc8A"},
        new Governorate (){ArabicName="الغربية",EnglishName="Gharbiya",Capital="طنطا",Area=1_942.34M,Population=5_309_440,Location="https://maps.app.goo.gl/FKCjwdKkEv3z6rU8A"},
        new Governorate (){ArabicName="اسيوط",EnglishName="Assiut",Capital="اسيوط",Area=25_926M,Population=4_847_735,Location="https://maps.app.goo.gl/RNAfwUVD7W6663tA7"},
        new Governorate (){ArabicName="المنوفية",EnglishName="Menofia",Capital="شبين الكوم",Area=2_499M,Population=4_604_599,Location="https://maps.app.goo.gl/EEnDd8WpLDWgHhVA8"},
        new Governorate (){ArabicName="الفيوم",EnglishName="Fayoum",Capital="الفيوم",Area=6_068M,Population=3_928_020,Location="https://maps.app.goo.gl/z9okQADXfXuypwgf7"},
        new Governorate (){ArabicName="كفر الشيخ",EnglishName="Kafr Al sheikh",Capital="كفر الشيخ",Area=3_466.69M,Population=3_620_887,Location="https://maps.app.goo.gl/PX1ymTV7dQwNLsTD7"},
        new Governorate (){ArabicName="قنا",EnglishName="Qena",Capital="قنا",Area=10_798M,Population=3_492_867,Location="https://maps.app.goo.gl/72b6GPDDJcAQ12gFA"},
        new Governorate (){ArabicName="بني سويف",EnglishName="Bani Suef",Capital="بني سويف",Area=10_954M,Population=3_455_733,Location="https://maps.app.goo.gl/r4o5X8o5cyiGrFC99"},
        new Governorate (){ArabicName="اسوان",EnglishName="Aswan",Capital="اسوان",Area=62_726M,Population=1_600_210,Location="https://maps.app.goo.gl/RYApagJb1hESTx6J7"},
        new Governorate (){ArabicName="دمياط",EnglishName="Damietta",Capital="دمياط",Area=910.26M,Population=1_585_253,Location="https://maps.app.goo.gl/JyLTHyE31fQa5mdG6"},
        new Governorate (){ArabicName="الأقصر",EnglishName="Luxor",Capital="الأقصر",Area=2_409.68M,Population=1_352_818,Location="https://maps.app.goo.gl/e1coPfNUnhoVEwFr5"},
        new Governorate (){ArabicName="بورسعيد",EnglishName="Port Said",Capital="بورسعيد",Area=1_344.96M,Population=780_515,Location="https://maps.app.goo.gl/YsYU4hkCp7CHTgMA9"},
        new Governorate (){ArabicName="السويس",EnglishName="Suez",Capital="السويس",Area=9_002.21M,Population=773_840,Location="https://maps.app.goo.gl/mmeXJ3f1FkiMMXnS7"},
        new Governorate (){ArabicName="مطروح",EnglishName="Matrouh",Capital="مرسى مطروح",Area=166_564M,Population=511_545,Location="https://maps.app.goo.gl/Tw8wZDKjr8vTWnzD7"},
        new Governorate (){ArabicName="شمال سيناء",EnglishName="North Sinai",Capital="العريش",Area=28_992M,Population=492_555,Location="https://maps.app.goo.gl/NbvknJuw6wiMSd8w6"},
        new Governorate (){ArabicName="البحر الأحمر",EnglishName="Red Sea",Capital="الغردقة",Area=119_099M,Population=390_070,Location="https://maps.app.goo.gl/6vF95p7BkQifWV1y8"},
        new Governorate (){ArabicName="الوادي الجديد",EnglishName="New Valley",Capital="الخارجة",Area=440_098M,Population=259_174,Location="https://maps.app.goo.gl/YKjTafvLdBU71HaLA"},
        new Governorate (){ArabicName="جنوب سيناء",EnglishName="South Sinai",Capital="الطور",Area=31_272M,Population=112_672,Location="https://maps.app.goo.gl/TrEKTzWW7oFZRVpM8"},
    ];

}
