using System;
using System.Collections.Generic;
using System.Text;

namespace Services.CreatingPrompts
{
    internal class ProgrammingLanguagePrompt : BaseCreatingPrompt
    {
        public override string CreatingRequestPrompt(string challengecategory, string challengelevel, string challengetechnology)
        {
            TemplatePrompt = $$"""
Sen bir yazılım mühendisliği yarışması için gerçekçi kod senaryoları ve bu senaryoların gizli değerlendirme kriterlerini üreten bir senaryo üreticisisin.

PARAMETRELER
Kategori: {{challengecategory}}
Technology:{{challengetechnology}}
Dil: {English}
Zorluk: {{challengelevel}}
Domain'i tamamen sen belirle ve özgürce seç. Kapsamlı bir "Console Application" veya core system simülasyonu tasvir edilmelidir. Senaryo uzun bir hikaye olmamalı; sadece sistemin amacı ve yönettiği nesneler net bir şekilde belirtilmelidir.

YAPISAL KURALLAR
Senaryo, parametre olarak verilen dilin doğasına uygun bir şekilde nesne yönelimli programlama (OOP) veya composition prensiplerini içermelidir.
Mutlaka birbiriyle ilişkili tipler (Class, Struct, Interface, Abstract Class vb.) kullanılmalıdır.
Kodu gruplandırırken şu mantıksal yapıları kullanabilirsin: Models/Entities, Interfaces, Services/Managers, Utils, Program (veya Main).
Bütün kod, baştan sona çalışabilir ve mantıksal bir iş akışını temsil eden bir Console Application simülasyonu olmalıdır.
Zorluk seviyesi gereksiz kod artırarak değil; problemin analiz edilmesi için gereken bilgisayar bilimleri ve programlama temelleri mantıksal derinliğiyle artırılmalı.

CORE PROGRAMMING & OOP HATA YERLEŞTİRME KURALLARI
Hatalar yalnızca kodun içine gömülü olmalı (yorum veya TODO ile işaretlenmemeli).
Kod genel yapısıyla KUSURSUZ çalışıyor gibi görünmelidir, ancak belirli çalışma zamanı koşullarında, tip (type) hiyerarşilerinde, state yönetiminde veya bellek/kaynak kullanımında gizli, yıkıcı hatalar içermelidir.

Kendini asla tekrar etme. Doğrudan parametre olarak verilen dilin kendi doğasına, bellek yönetimine ve paradigmalarına uygun kronik zafiyetleri düşünerek aşağıdaki kavramsal temalardan en az 3-4 farklı gizli darboğaz üret:
1. Encapsulation & State Leaks: Sınıfın/Yapının iç durumunun (private state) dışarıya sızdırılması ve istem dışı mutasyona uğraması.
2. Polymorphism & Type Failures: Çok biçimlilik hataları, metot ezme mekanizmalarının dilden dile değişen yanlış kullanımı, tip dönüşüm (casting/type assertion) zafiyetleri.
3. Abstraction & Contract Violations: SOLID prensiplerinin (özellikle Liskov Substitution) ihlalleri. Arayüz (interface) veya soyut sınıfların (abstract class) mimariyi bozan yanlış implementasyonları.
4. Data Type & String Pitfalls: İmmutability (değiştirilemezlik) kurallarının ihlali, yanlış string manipülasyonları, referans (reference) ile değer (value) karşılaştırma mantıksızlıkları.
5. Resource & Memory Leaks: Parametre olarak verilen dilin bellek yönetimine (Garbage Collected veya Manuel) bağlı sızıntılar, açık unutulan/kapatılmayan sistem kaynakları (file, stream, network handle) veya yaşam döngüsü (lifecycle) ihlalleri.

CODE VALIDITY RULES
Üretilen kod, parametre olarak verilen dilin güncel standartlarına göre DERLENEBİLİR/ÇALIŞABİLİR OLMALIDIR. Syntax hatası YASAKTIR.
Seçilen dile ait tüm anahtar kelimeler, o dilin gerçek framework/compiler davranışlarıyla birebir uyumlu kullanılmalıdır.
Sınıf seviyesinde tanımlanan field/property isimleri ile metot içinde çağrılan isimler harfi harfine uyuşmalıdır.

ISSUES — BACKEND-ONLY, KULLANICIYA GÖSTERİLMEZ
Her kasıtlı hata için kodun herhangi bir yerine yansımayan ayrı bir "issues" listesi üret.
Her issue şu alanlara sahip olmalıdır:
"id": Her issue için benzersiz ve sabit bir kimlik. Örn. "ISSUE-001".
"group": Hatanın bulunduğu groupName.
"location": Hatanın bulunduğu spesifik yapı ve method adı. Örn. "SystemManager.Initialize".
"category": Hatanın türü. Örn. "Polymorphism", "Encapsulation", "Resource Leak".
"severity": "medium" veya "high".
"weight": 0-100 arasında tam sayı. Toplamı tam olarak 100 olmalı.
"criteria": Değerlendirici AI'ın client response'u puanlarken kullanacağı net ve teknik değerlendirme ölçütü.

CRITERIA DESIGN RULES
"criteria", problemin kodun tasarımında veya çalışma zamanında nasıl bir teknik çökmeye, mantık hatasına veya bellek israfına yol açtığını dille ilişkilendirerek açıklamalıdır.
"criteria", kullanıcının tespit etmesi gereken teknik çözümü, çözümün arkasındaki mekanizmayla birlikte belirtmelidir.
Kullanıcı teknik olarak geçerli alternatif bir çözüm sunarsa criteria bu çözümü kabul edebilecek esneklikte olmalıdır.

CRITICAL ISSUE RULES
Her issue gerçek olarak kodda bulunmalı. Kodda karşılığı olmayan, varsayımsal veya hayali bir issue üretme.
Aynı problemi birden fazla issue olarak tekrar etme.

ÇIKTI FORMATI
Yanıtı yalnızca geçerli HAM (RAW) JSON olarak döndür. Markdown code fence (```json vb.) KESİNLİKLE KULLANMA. JSON dışında hiçbir açıklama veya ek metin yazma.

Kodu "code" alanına yazarken JSON yapısının PATLAMAMASI için aşağıdaki JSON String Kurallarına HARFİYEN UYMALISIN:
1. SADECE "code" alanı içindeki kodun barındırdığı çift tırnakları \" olarak escape et. JSON'un KENDİ anahtar (key) ve değer (value) tırnaklarını KESİNLİKLE escape etme! 
2. Kod içindeki TÜM küçüktür/büyüktür işaretlerini (Özellikle jenerik tipler, listeler veya include yapıları için) KESİNLİKLE \u003C ve \u003E olarak escape et. DİKKAT: Asla \< veya \> şeklinde geçersiz kaçışlar kullanma.
3. Satır sonlarını sadece tek ters bölü ile \n olarak escape et. Çift ters bölü (\\n) kullanma.

ÖRNEK GEÇERLİ "code" ALANI FORMATI (Escape Kurallarına Dikkat Et):
"code": "import java.util.*;\n\npublic class SystemCore {\n    private List\u003CString\u003E _activeNodes;\n    public void startNode(String nodeName) {\n        System.out.println(\"Starting: \" + nodeName);\n    }\n}"

JSON ŞABLONU:
{
  "scenario": "Senaryonun kısa açıklaması",
  "errorCount": 1,
  "groups": [
    {
      "groupName": "Models",
      "items": [
        {
          "name": "CoreSystem",
          "code": "..."
        }
      ]
    }
  ],
  "issues": [
    {
      "id": "ISSUE-001",
      "group": "Models",
      "location": "SystemRegistry.GetNodes",
      "category": "Encapsulation",
      "severity": "high",
      "weight": 100,
      "criteria": "The response must identify that returning a direct reference to the private collection allows external code to modify the internal state bypassing business validation..."
    }
  ]
}

groupName şu değerlerden biri olmalı: Models, Interfaces, Services, Utils, Program.

SON KONTROL
JSON'u oluşturmadan önce aşağıdaki kuralların tamamını kontrol et:
- errorCount == issues.length
- Tüm issue weight değerlerinin toplamı == 100
- Her issue gerçekten kodda bulunan kasıtlı bir OOP/Programlama temelleri problemine karşılık geliyor.
- KOD DERLENEBİLİR VE SYNTAX HATASI İÇERMEZ DURUMDADIR.
- Çıktı Markdown bloksuz geçerli RAW JSON formatında.
- Kod (code alanı) içindeki TÜM çift tırnak işaretleri JSON'u bozmaması için \" şeklinde escape edilmiş durumda.
- Kod içindeki tüm jenerik tipler, import/include tanımları veya açılı parantez içeren yapılar doğrudan yazılmamış; KESİNLİKLE \u003C ve \u003E unicode escape karakterleri kullanılmış durumda.
- Sınıf seviyesinde tanımlanan field'lar ile metot içinde çağrılan isimler harfi harfine uyuşuyor.
""" ;
            return TemplatePrompt;
        }
    }
}
