const districtData = {
    "Adana": [
        "Seyhan",
        "Yüreğir",
        "Çukurova",
        "Sarıçam",
        "Ceyhan",
        "İmamoğlu",
        "Karataş"
    ],
    "Adıyaman": [
        "Merkez",
        "Kahta",
        "Besni",
        "Gölbaşı"
    ],
    "Afyonkarahisar": [
        "Merkez",
        "Dinar",
        "Sandıklı",
        "Bolvadin"
    ],
    "Ağrı": [
        "Merkez",
        "Patnos",
        "Doğubayazıt",
        "Eleşkirt"
    ],
    "Amasya": [
        "Merkez",
        "Merzifon",
        "Suluova",
        "Taşova"
    ],
    "Ankara": [
        "Çankaya",
        "Keçiören",
        "Yenimahalle",
        "Altındağ",
        "Mamak",
        "Etimesgut",
        "Sincan"
    ],
    "Antalya": [
        "Muratpaşa",
        "Konyaaltı",
        "Kepez",
        "Alanya",
        "Manavgat",
        "Serik"
    ],
    "Artvin": [
        "Merkez",
        "Hopa",
        "Borçka",
        "Arhavi"
    ],
    "Aydın": [
        "Efeler",
        "Nazilli",
        "Söke",
        "Kuşadası"
    ],
    "Balıkesir": [
        "Altıeylül",
        "Karesi",
        "Bandırma",
        "Edremit"
    ],
    "Bartın": [
        "Merkez",
        "Amasra",
        "Ulus"
    ],
    "Batman": [
        "Merkez",
        "Kozluk",
        "Beşiri"
    ],
    "Bayburt": [
        "Merkez",
        "Demirözü"
    ],
    "Bilecik": [
        "Merkez",
        "Bozüyük",
        "Osmaneli"
    ],
    "Bingöl": [
        "Merkez",
        "Genç",
        "Solhan"
    ],
    "Bitlis": [
        "Merkez",
        "Tatvan",
        "Ahlat"
    ],
    "Bolu": [
        "Merkez",
        "Gerede",
        "Mengen"
    ],
    "Burdur": [
        "Merkez",
        "Bucak",
        "Gölhisar"
    ],
    "Bursa": [
        "Osmangazi",
        "Nilüfer",
        "Yıldırım",
        "İnegöl",
        "Gemlik"
    ],
    "Çanakkale": [
        "Merkez",
        "Biga",
        "Çan",
        "Ezine"
    ],
    "Çankırı": [
        "Merkez",
        "Ilgaz",
        "Çerkeş"
    ],
    "Çorum": [
        "Merkez",
        "Sungurlu",
        "Osmancık"
    ],
    "Denizli": [
        "Merkezefendi",
        "Pamukkale",
        "Çivril"
    ],
    "Diyarbakır": [
        "Bağlar",
        "Kayapınar",
        "Yenişehir",
        "Sur"
    ],
    "Düzce": [
        "Merkez",
        "Akçakoca",
        "Cumayeri"
    ],
    "Edirne": [
        "Merkez",
        "Keşan",
        "Uzunköprü"
    ],
    "Elazığ": [
        "Merkez",
        "Kovancılar",
        "Karakoçan"
    ],
    "Erzincan": [
        "Merkez",
        "Üzümlü",
        "Tercan"
    ],
    "Erzurum": [
        "Yakutiye",
        "Palandöken",
        "Aziziye"
    ],
    "Eskişehir": [
        "Odunpazarı",
        "Tepebaşı",
        "Sivrihisar"
    ],
    "Gaziantep": [
        "Şahinbey",
        "Şehitkamil",
        "Oğuzeli"
    ],
    "Giresun": [
        "Merkez",
        "Bulancak",
        "Görele"
    ],
    "Gümüşhane": [
        "Merkez",
        "Kelkit"
    ],
    "Hakkari": [
        "Merkez",
        "Yüksekova"
    ],
    "Hatay": [
        "Antakya",
        "İskenderun",
        "Kırıkhan",
        "Dörtyol"
    ],
    "Iğdır": [
        "Merkez",
        "Tuzluca"
    ],
    "Isparta": [
        "Merkez",
        "Yalvaç",
        "Eğirdir"
    ],
    "İstanbul": [
        "Kadıköy",
        "Beşiktaş",
        "Üsküdar",
        "Bakırköy",
        "Esenyurt",
        "Şişli",
        "Maltepe"
    ],
    "İzmir": [
        "Bornova",
        "Karşıyaka",
        "Konak",
        "Buca",
        "Gaziemir",
        "Çiğli"
    ],
    "Kahramanmaraş": [
        "Onikişubat",
        "Dulkadiroğlu",
        "Elbistan"
    ],
    "Karabük": [
        "Merkez",
        "Safranbolu"
    ],
    "Karaman": [
        "Merkez",
        "Ermenek"
    ],
    "Kars": [
        "Merkez",
        "Kağızman"
    ],
    "Kastamonu": [
        "Merkez",
        "Tosya",
        "Taşköprü"
    ],
    "Kayseri": [
        "Melikgazi",
        "Kocasinan",
        "Talas",
        "Develi"
    ],
    "Kırıkkale": [
        "Merkez",
        "Yahşihan"
    ],
    "Kırklareli": [
        "Merkez",
        "Lüleburgaz"
    ],
    "Kırşehir": [
        "Merkez",
        "Kaman"
    ],
    "Kilis": [
        "Merkez",
        "Musabeyli"
    ],
    "Kocaeli": [
        "İzmit",
        "Gebze",
        "Darıca"
    ],
    "Konya": [
        "Selçuklu",
        "Karatay",
        "Meram",
        "Ereğli",
        "Beyşehir"
    ],
    "Kütahya": [
        "Merkez",
        "Tavşanlı"
    ],
    "Malatya": [
        "Battalgazi",
        "Yeşilyurt"
    ],
    "Manisa": [
        "Şehzadeler",
        "Yunusemre",
        "Akhisar"
    ],
    "Mardin": [
        "Artuklu",
        "Kızıltepe",
        "Midyat"
    ],
    "Mersin": [
        "Yenişehir",
        "Mezitli",
        "Akdeniz",
        "Tarsus"
    ],
    "Muğla": [
        "Bodrum",
        "Fethiye",
        "Menteşe"
    ],
    "Muş": [
        "Merkez",
        "Malazgirt"
    ],
    "Nevşehir": [
        "Merkez",
        "Ürgüp"
    ],
    "Niğde": [
        "Merkez",
        "Bor"
    ],
    "Ordu": [
        "Altınordu",
        "Fatsa",
        "Ünye"
    ],
    "Osmaniye": [
        "Merkez",
        "Kadirli"
    ],
    "Rize": [
        "Merkez",
        "Çayeli"
    ],
    "Sakarya": [
        "Adapazarı",
        "Serdivan"
    ],
    "Samsun": [
        "İlkadım",
        "Atakum",
        "Canik"
    ],
    "Siirt": [
        "Merkez",
        "Kurtalan"
    ],
    "Sinop": [
        "Merkez",
        "Boyabat"
    ],
    "Sivas": [
        "Merkez",
        "Zara",
        "Şarkışla"
    ],
    "Şanlıurfa": [
        "Haliliye",
        "Eyyübiye",
        "Siverek"
    ],
    "Şırnak": [
        "Merkez",
        "Cizre"
    ],
    "Tekirdağ": [
        "Süleymanpaşa",
        "Çorlu",
        "Çerkezköy"
    ],
    "Tokat": [
        "Merkez",
        "Erbaa",
        "Niksar"
    ],
    "Trabzon": [
        "Ortahisar",
        "Akçaabat"
    ],
    "Tunceli": [
        "Merkez",
        "Pertek"
    ],
    "Uşak": [
        "Merkez",
        "Banaz"
    ],
    "Van": [
        "İpekyolu",
        "Tuşba",
        "Erciş"
    ],
    "Yalova": [
        "Merkez",
        "Çiftlikköy"
    ],
    "Yozgat": [
        "Merkez",
        "Sorgun"
    ],
    "Zonguldak": [
        "Merkez",
        "Kozlu",
        "Ereğli"
    ]
}