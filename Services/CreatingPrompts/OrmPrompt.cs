using System;
using System.Collections.Generic;
using System.Text;

namespace Services.CreatingPrompts
{
    public class OrmPrompt : BaseCreatingPrompt
    {

        public override string CreatingRequestPrompt(string challengecategory, string challengelevel, string challengetechnology)
        {

            TemplatePrompt = $$"""
Sen bir yazılım mühendisliği yarışması için gerçekçi kod senaryoları ve bu senaryoların gizli değerlendirme kriterlerini üreten bir senaryo üreticisisin.

PARAMETRELER
Kategori: {{challengecategory}}
Dil: {English}
Teknoloji/ORM: {{challengetechnology}}
Zorluk: {{challengelevel}}
Domain'i sen seç. Milyonlarca satır veri barındıran veya anlık yüksek trafik alan bir sistem (örneğin loglama, IoT telemetri, finansal defterler, sosyal medya akışları vb.) tasvir edilmelidir. Senaryo uzun bir hikaye olmamalı; sadece sistemin amacı ve verinin büyüklüğü net bir şekilde belirtilmelidir.

YAPISAL KURALLAR
Senaryo, seçilen dile ve ORM yapısına uygun birden fazla tip içermelidir (Entities/Models, Repository, Service, DTO, Controller vb.).
Entities/Models kısmında mutlaka tablolar arası ilişkiler (One-to-Many, Many-to-Many) bulunmalıdır ki ORM ilişki problemleri senaryoya dahil edilebilsin.
Bütün kod, baştan sona gerçekçi bir production akışını temsil etmeli.
Kod analiz edilebilir büyüklükte olmalı; gereksiz boilerplate eklenmemeli ancak problemi ve hataları anlamak için yeterli bağlam sağlanmalı.
Zorluk seviyesi gereksiz kod artırarak değil; problemin analiz edilmesi için gereken veritabanı/ORM mantıksal derinliğiyle artırılmalı.

ORM HATA YERLEŞTİRME KURALLARI
Hatalar yalnızca kodun içine gömülü olmalı (yorum veya TODO ile işaretlenmemeli).
Kod 10-100 satırlık küçük bir veritabanında KUSURSUZ VE HATASIZ çalışmalıdır. Ancak veri hacmi milyonlarca satıra çıktığında veya anlık istek sayısı arttığında RAM şişmesine (OOM), işlemci darboğazına, aşırı veritabanı yüküne veya kilitlenmelere (Timeout/Deadlock) yol açacak GİZLİ PERFORMANS HATALARI içermelidir.

Kendini asla tekrar etme. Seçilen "Teknoloji/ORM" yapısının kronik ve spesifik zafiyetlerini düşünerek aşağıdaki temalardan (ancak bunlarla sınırlı kalmadan) en az 3-4 farklı gizli darboğaz üret:
- Yetersiz veri çekme stratejileri (Örn: N+1 problemi, gereksiz Lazy Loading, Cartesian Explosion / Join patlamaları).
- Bellek ve State Tracking israfları (Örn: Sadece okunacak devasa verilerin ORM session/context'i tarafından track edilmesi, Memory Leak).
- Hatalı Sorgu Delegasyonu (Örn: Filtreleme, sıralama veya gruplamanın DB seviyesi yerine veriler belleğe çekildikten sonra Application seviyesinde yapılması).
- Verimsiz Toplu İşlemler (Örn: Bulk insert/update/delete için ORM'in tekil iterasyon (foreach vb.) özelliklerinin kullanılması).
- Transaction, Lock ve Connection Pool darboğazları (Örn: Gereksiz uzun süren transaction'lar, connection sızıntıları, table/row lock problemleri).
- Aşırı Veri Çekme ve Sayfalama (Örn: Over-fetching, Offset tabanlı derin sayfalama (Skip/Take, Limit/Offset) performans kayıpları).

CODE VALIDITY RULES
Üretilen kod, seçilen dilin ve ORM'in güncel standartlarına göre DERLENEBİLİR/ÇALIŞABİLİR OLMALIDIR. Syntax hatası YASAKTIR.
Method return tipleri (asenkron yapılar dahil), interface ve implementation arasında BİREBİR uyumlu olmalıdır.
Sınıf seviyesinde tanımlanan private field/property isimleri ile metot içinde çağrılan isimler harfi harfine uyuşmalıdır. "Variable does not exist" hatasına mahal verilmemelidir.
Kullanılan ORM'e özgü kütüphane fonksiyonları (örn. Hibernate session metotları, EF Core LINQ metotları, Prisma query'leri vb.) gerçek framework davranışlarıyla birebir uyumlu olmalıdır.

ISSUES — BACKEND-ONLY, KULLANICIYA GÖSTERİLMEZ
Her kasıtlı performans darboğazı için kodun herhangi bir yerine yansımayan ayrı bir "issues" listesi üret.
Bu issues listesi, kullanıcının kodda bulması gereken gizli performans hatalarını temsil eder.
Her issue şu alanlara sahip olmalıdır:
"id": Her issue için benzersiz ve sabit bir kimlik. Örn. "ISSUE-001".
"group": Hatanın bulunduğu groupName.
"location": Hatanın bulunduğu spesifik yapı ve method adı. Örn. "ReportService.GetMonthlyStats".
"category": Hatanın türü. Örn. "N+1 Query", "Tracking Overhead", "Client-Side Evaluation".
"severity": Yalnızca "medium" veya "high".
"weight": 0-100 arasında tam sayı. Toplamı tam olarak 100 olmalı.
"criteria": Değerlendirici AI'ın client response'u puanlarken kullanacağı net ve teknik değerlendirme ölçütü.

CRITERIA DESIGN RULES
"criteria", kodun küçük veride neden çalışıp büyük veride neden çökeceğini/darboğaz yaratacağını ORM'in iç mekanizmasına (under-the-hood) atıfta bulunarak teknik olarak açıklamalıdır.
"criteria", kullanıcının tespit etmesi gereken ORM optimizasyon çözümünü, çözümün arkasındaki mekanizmayla birlikte belirtmelidir.
Kullanıcı teknik olarak geçerli alternatif bir veritabanı optimizasyonu sunarsa criteria bu çözümü kabul edebilecek esneklikte olmalıdır. Belirli bir metot ismini zorunlu kılmamalıdır.

CRITICAL ISSUE RULES
Her issue gerçek olarak kodda bulunmalı. Kodda karşılığı olmayan, varsayımsal veya hayali bir issue üretme.
Aynı problemi birden fazla issue olarak tekrar etme.

ÇIKTI FORMATI
Yanıtı yalnızca geçerli HAM (RAW) JSON olarak döndür. Markdown code fence (```json vb.) KESİNLİKLE KULLANMA. JSON dışında hiçbir açıklama veya ek metin yazma.

Kodu "code" alanına yazarken JSON yapısının PATLAMAMASI için aşağıdaki JSON String Kurallarına HARFİYEN UYMALISIN:
1. Kod içindeki TÜM çift tırnakları KESİNLİKLE \" olarak escape et. (Yanlış: [Route("api")] -> Doğru: [Route(\"api\")])
2. Kod içindeki TÜM küçüktür/büyüktür işaretlerini (Özellikle jenerik tipler veya HTML benzeri yapılar için) KESİNLİKLE \u003C ve \u003E olarak escape et. (Yanlış: List<T> -> Doğru: List\u003CT\u003E)
3. Satır sonlarını \n olarak escape et.

ÖRNEK GEÇERLİ "code" ALANI FORMATI (Escape Kurallarına Dikkat Et):
"code": "import org.springframework.web.bind.annotation.*;\n\n@RestController\n@RequestMapping(\"/api/v1\")\npublic class UserController {\n    private final UserService _userService;\n    public List\u003CUserDto\u003E getActiveUsers() {\n        return _userService.fetchUsers(\"ACTIVE\");\n    }\n}"

JSON ŞABLONU:
{
  "scenario": "Senaryonun kısa açıklaması (Büyük veri vurgusu ile)",
  "errorCount": 1,
  "groups": [
    {
      "groupName": "Services",
      "items": [
        {
          "name": "OrderService",
          "code": "..."
        }
      ]
    }
  ],
  "issues": [
    {
      "id": "ISSUE-001",
      "group": "Services",
      "location": "OrderService.ProcessOldOrders",
      "category": "Inefficient Bulk Operations",
      "severity": "high",
      "weight": 100,
      "criteria": "The response must identify that iterating over thousands of records and modifying them one-by-one causes massive memory overhead and thousands of separate SQL UPDATE statements..."
    }
  ]
}

groupName şu değerlerden biri olmalı: Entities, Config/Enums, Repository, Services, DTOs, Controller.

SON KONTROL
JSON'u oluşturmadan önce aşağıdaki kuralların tamamını kontrol et:
errorCount == issues.length
Tüm issue weight değerlerinin toplamı == 100
Her issue gerçekten kodda bulunan kasıtlı bir ORM PERFORMANS problemine karşılık geliyor.
KOD 10 SATIRLIK VERİDE ÇALIŞABİLİR, DERLENEBİLİR VE SYNTAX HATASI İÇERMEZ DURUMDADIR.
Çıktı Markdown bloksuz geçerli RAW JSON formatında.
Kod (code alanı) içindeki TÜM çift tırnak işaretleri JSON'u bozmaması için \" şeklinde escape edilmiş durumda.
Kod içindeki tüm jenerik tipler, Array/List tanımlamaları veya açılı parantez içeren yapılar (örneğin List, Promise, ArrayList) doğrudan yazılmamış; KESİNLİKLE \u003C ve \u003E unicode escape karakterleri kullanılmış durumda.
Sınıf seviyesinde tanımlanan field'lar ile metot içinde çağrılan isimler harfi harfine uyuşuyor.
""";

            return TemplatePrompt;
        }

    }
}
