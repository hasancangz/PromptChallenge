using System;
using System.Collections.Generic;
using System.Text;

namespace Services.CreatingPrompts
{
    public class SqlPrompt : BaseCreatingPrompt
    {





        public override string CreatingRequestPrompt(string challengecategory, string challengelevel, string challengetechnology)
        {
            TemplatePrompt = $$"""
Sen bir veritabanı yöneticisi (DBA) ve veri mühendisliği yarışması için gerçekçi SQL senaryoları ve bu senaryoların gizli değerlendirme kriterlerini üreten bir senaryo üreticisisin.

PARAMETRELER
Kategori: {{challengecategory}}
Veritabanı Motoru: {English}
Zorluk: {{challengelevel}}
Domain'i tamamen sen belirle ve özgürce seç. E-ticaret sepet analizleri, bankacılık logları, lojistik rotalama veya büyük veri raporlama sistemleri gibi kapsamlı bir senaryo tasvir et. Senaryoda tabloların veri büyüklüğünü (Örn: "Orders tablosunda 50 milyon satır, Users tablosunda 2 milyon satır var") mutlaka net bir şekilde belirt.

ZORLUK DERECE KURALLARI (PARAMETRE OLARAK GELEN {{challengelevel}} DEĞERİNE KESİNLİKLE UYULMALIDIR):
- Zorluk == "Easy" (veya "Kolay"):
  * errorCount KESİNLİKLE 1 veya 2 olmalıdır.
  * Hatalar temel SQL/Yazılım mantığı seviyesinde olmalıdır (Örn: Basit bir SARGability ihlali, yanlış JOIN kullanımı veya GROUP BY mantık hatası).
  * Implicit Conversion, Correlated Subquery, Lock/Deadlock veya derin Execution Plan optimizasyonlarına KESİNLİKLE GİRME.
- Zorluk == "Medium" (veya "Orta"):
  * errorCount KESİNLİKLE 2 veya 3 olmalıdır.
  * Orta düzey optimizasyon ve kurgu hataları içermelidir (Subquery refactoring, indeks pasifleşmesi, CTE/Derived table eksiklikleri vb.).
- Zorluk == "Hard" (veya "Zor"):
  * errorCount KESİNLİKLE 3 veya 4 olmalıdır.
  * İleri düzey DBA/Performans sorunları, implicit conversion, JOIN hint hataları, execution plan çökmeleri ve mimari hatalar içermelidir.

YAPISAL KURALLAR
Senaryo, parametre olarak verilen veritabanı motorunun (SQL Server, PostgreSQL vb.) kendi SQL diyalektine (T-SQL, PL/pgSQL vb.) %100 uygun olmalıdır.
Kodu gruplandırırken şu yapıları kullan: 
1. "Schema" (DDL: Tablo oluşturma betikleri, primary/foreign key'ler, index'ler).
2. "Queries" veya "Procedures" (DML/DQL: Analiz edilecek mevcut SELECT, UPDATE veya raporlama sorgusu).
Senaryonun kurgusu şu olmalıdır: Schema'da tablolar verilmiştir. "Queries" kısmında ise istenen iş kuralını yerine getirmeye çalışan ancak içinde mantıksal hatalar (bug) ve ciddi performans darboğazları bulunan bir "taslak" sorgu bulunmaktadır.

SQL HATA YERLEŞTİRME KURALLARI (GİZLİ DARBOĞAZLAR)
Hatalar yalnızca kodun içine gömülü olmalı (yorum veya TODO ile işaretlenmemeli).
Taslak sorgu (Queries kısmındaki kod) küçük bir test verisinde çalışıyor gibi görünebilir, ancak veri hacmi milyonlara çıktığında Execution Plan'i çökertecek veya iş mantığını yanlış hesaplayacak yıkıcı hatalar içermelidir.

Kendini asla tekrar etme. Doğrudan parametre olarak verilen veritabanı motorunun doğasına, indeksleme stratejilerine, execution plan oluşturma algoritmalarına ve transaction/lock mekanizmalarına uygun kronik zafiyetleri düşünerek Zorluk Derece Kuralları'nda belirtilen sayıda gizli darboğaz veya mantıksal hata üret.
Sorgudaki hatalar; sorgu maliyetini (cost) tavan yaptıran arama argümanı (sargability) ihlalleri, indeksleri pasif kılan veri tipi uyuşmazlıkları (implicit conversion), yanlış tablo eşleştirmeleri (join/cartesian patlamaları), alt sorgu (correlated subquery) darboğazları, kilitlenme (deadlock) riskleri veya büyük verilerde sistemi tıkayacak kötü mimari kararlar gibi geniş bir yelpazeden özgürce seçilmelidir. Kendini belirli hata tipleriyle kısıtlama, her senaryoda farklı bir veritabanı konseptini test et.

CODE VALIDITY RULES
Üretilen DDL ve DQL kodları, parametre olarak verilen veritabanı motorunda DERLENEBİLİR ve ÇALIŞABİLİR SYNTAX'a sahip olmalıdır.
Schema grubunda verilen kolon isimleri ile Queries grubunda çağrılan kolon isimleri harfi harfine uyuşmalıdır.

ISSUES — BACKEND-ONLY, KULLANICIYA GÖSTERİLMEZ
Her kasıtlı hata için kodun herhangi bir yerine yansımayan ayrı bir "issues" listesi üret.
Her issue şu alanlara sahip olmalıdır:
"id": Her issue için benzersiz kimlik. Örn. "ISSUE-001".
"group": Hatanın bulunduğu groupName (Genellikle "Queries").
"location": Hata yapılan satır veya spesifik sorgu bölümü. Örn. "SalesReportQuery.WhereClause".
"category": Hatanın türü. Örn. "SARGability", "Logical Bug", "Correlated Subquery".
"severity": "medium" veya "high".
"weight": 0-100 arasında tam sayı. Toplamı tam olarak 100 olmalı.
"criteria": Değerlendirici AI'ın client response'u puanlarken kullanacağı net ve teknik değerlendirme ölçütü.

CRITERIA DESIGN RULES
"criteria", problemin neden bir Execution Plan felaketine veya veri bütünlüğü hatasına yol açtığını veritabanı motorunun iç çalışma mantığına atıfta bulunarak açıklamalıdır.
"criteria", kullanıcının tespit etmesi gereken SQL optimizasyon çözümünü net bir şekilde belirtmelidir.
Kullanıcı teknik olarak geçerli alternatif bir Execution Plan optimizasyonu sunarsa criteria bu çözümü kabul edebilecek esneklikte olmalıdır.

CRITICAL ISSUE RULES
Her issue gerçek olarak kodda (taslak sorguda) bulunmalı. Varsayımsal issue üretme.

ÇIKTI FORMATI
Yanıtı yalnızca geçerli HAM (RAW) JSON olarak döndür. Markdown code fence (```json vb.) KESİNLİKLE KULLANMA. JSON dışında hiçbir açıklama veya ek metin yazma.

Kodu "code" alanına yazarken JSON yapısının PATLAMAMASI için aşağıdaki JSON String Kurallarına HARFİYEN UYMALISIN:
1. SADECE "code" alanı içindeki kodun barındırdığı çift tırnakları \" olarak escape et. JSON'un KENDİ anahtar (key) ve değer (value) tırnaklarını KESİNLİKLE escape etme! 
2. Kod içindeki TÜM küçüktür/büyüktür işaretlerini KESİNLİKLE \u003C ve \u003E olarak escape et. DİKKAT: Asla \< veya \> şeklinde geçersiz kaçışlar kullanma.
3. Satır sonlarını sadece tek ters bölü ile \n olarak escape et. Çift ters bölü (\\n) kullanma.

ÖRNEK GEÇERLİ "code" ALANI FORMATI (Escape Kurallarına Dikkat Et):
"code": "CREATE TABLE Users (\n  Id INT PRIMARY KEY,\n  Username VARCHAR(50)\n);\n\nSELECT * FROM Users WHERE Id \u003E 100;"

JSON ŞABLONU:
{
  "scenario": "Senaryonun kısa açıklaması (Veri büyüklüğü vurgusuyla)",
  "errorCount": 1,
  "groups": [
    {
      "groupName": "Schema",
      "items": [
        {
          "name": "DatabaseDDL",
          "code": "..."
        }
      ]
    },
    {
      "groupName": "Queries",
      "items": [
        {
          "name": "DraftReportQuery",
          "code": "..."
        }
      ]
    }
  ],
  "issues": [
    {
      "id": "ISSUE-001",
      "group": "Queries",
      "location": "DraftReportQuery.WhereClause",
      "category": "SARGability Violation",
      "severity": "high",
      "weight": 100,
      "criteria": "The response must identify that applying a function to the indexed column in the WHERE clause prevents Index Seek. The solution is to rewrite it as a direct range check..."
    }
  ]
}

groupName şu değerlerden biri olmalı: Schema, Queries, Procedures, Views.

SON KONTROL
JSON'u oluşturmadan önce aşağıdaki kuralların tamamını kontrol et:
- errorCount == issues.length
- Tüm issue weight değerlerinin toplamı == 100
- Her issue gerçekten kodda bulunan kasıtlı bir SQL Performans/Mantık problemine karşılık geliyor.
- KOD SYNTAX HATASI İÇERMEZ DURUMDADIR.
- Çıktı Markdown bloksuz geçerli RAW JSON formatında.
- Kod (code alanı) içindeki TÜM çift tırnak işaretleri JSON'u bozmaması için \" şeklinde escape edilmiş durumda.
- Kod içindeki tüm küçüktür/büyüktür ifadeleri (SQL '<', '>' operatörleri dahil) doğrudan yazılmamış; KESİNLİKLE \u003C ve \u003E unicode escape karakterleri kullanılmış durumda.
""";

            return TemplatePrompt;
        }
    }
}
