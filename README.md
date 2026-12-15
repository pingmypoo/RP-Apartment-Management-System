<div align="center">

<!-- Header Banner (XML-safe &amp; encoding: %26amp%3B) -->
<img src="https://capsule-render.vercel.app/api?type=waving&color=0:0f766e,50:10b981,100:0284c7&height=195&section=header&text=RP%20Apartment%20Management%20System&fontSize=34&fontColor=ffffff&animation=fadeIn&fontAlignY=36&desc=C%23%20.NET%20WinForms%20Desktop%20Application%20%E2%80%A2%20SQL%20Server%20%28T-SQL%29%20%E2%80%A2%20ADO.NET%20Data%20Layer&descAlignY=58&descSize=15" width="100%" alt="RP Apartment Management System Banner" />

<p align="center">
  <img src="https://img.shields.io/badge/C%23-.NET_Framework_4.7.2-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt="C# .NET Framework" />
  <img src="https://img.shields.io/badge/UI-Windows_Forms_(WinForms)-0078D6?style=for-the-badge&logo=windows&logoColor=white" alt="WinForms" />
  <img src="https://img.shields.io/badge/SQL_Server-T--SQL_%26_SQLEXPRESS-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white" alt="SQL Server" />
  <img src="https://img.shields.io/badge/Data_Access-ADO.NET_(Parameterized)-10b981?style=for-the-badge" alt="ADO.NET" />
  <img src="https://img.shields.io/badge/Database_Design-6--Table_ER_Schema-0284c7?style=for-the-badge" alt="ER Diagram" />
</p>

<p align="center">
  <b>โปรแกรมเดสก์ท็อปบริหารจัดการหอพักแบบครบวงจร พัฒนาด้วย C# (.NET WinForms) และฐานข้อมูลเชิงสัมพันธ์ Microsoft SQL Server ครอบคลุม 7 โมดูลการทำงานตั้งแต่จัดการห้องพัก ครุภัณฑ์ ผู้เช่า สัญญาเช่า ไปจนถึงการชำระเงินรายงวดและระบบค้นหาแบบ Master–Detail</b><br/>
  <i>A 7-module Windows desktop apartment management system built with C# (.NET Framework WinForms), ADO.NET parameterized data access, and a normalized 6-table Microsoft SQL Server relational database.</i>
</p>

</div>

---

## 📌 Overview | ภาพรวมโปรเจกต์

**RP Apartment Management System** คือแอปพลิเคชันเดสก์ท็อปบนระบบปฏิบัติการ Windows สำหรับบริหารจัดการข้อมูลหอพักอย่างเป็นระบบ ออกแบบโดยยึดหลัก **Relational Database Design (ER Diagram & Data Dictionary)** ร่วมกับสถาปัตยกรรมการเชื่อมต่อฐานข้อมูลแบบรวมศูนย์ผ่านคลาส **`DatabaseHelper`** (`ADO.NET` / `System.Data.SqlClient`)

ตัวโปรแกรมรวบรวมกระบวนการทำงานหลักของธุรกิจหอพักไว้ในหน้าต่าง **Multi-Tab GUI 7 โมดูล** พร้อมไฟสถานะตรวจสอบการเชื่อมต่อฐานข้อมูลแบบเรียลไทม์ ระบบอัปโหลดและแสดงผลรูปภาพ (รูปผู้เช่าและรูปครุภัณฑ์) ระบบปรับปรุงสถานะห้องว่างอัตโนมัติตามสัญญาเช่า และการค้นหาข้อมูลประวัติการเช่า–ชำระเงินแบบ **Master–Detail DataGridView**

---

## ✨ 7 Core Application Modules | โมดูลการทำงานหลักทั้ง 7 ส่วน

| # | Module | Main Capabilities |
| :-: | :--- | :--- |
| **1** | 🏢 **Room Management (`ROOM`)** | จัดการข้อมูลห้องพัก (เพิ่ม / แก้ไข / ลบ หมายเลขห้อง ชั้น และสถานะห้องว่าง `IsVacant`) พร้อมตัวกรองค้นหาห้องพักแยกตามสถานะ (**ห้องว่าง** / **ไม่ว่าง** / **ทั้งหมด**) |
| **2** | 🗂️ **Facility Categories (`FACILITY_TYPE`)** | จัดการหมวดหมู่สิ่งอำนวยความสะดวกและครุภัณฑ์มาตรฐานภายในหอพัก (เช่น ตู้เย็น, โทรทัศน์, เครื่องทำน้ำอุ่น, เตียงนอน, ตู้เสื้อผ้า) |
| **3** | 🛋️ **Room Facilities & Assets (`FACILITY`)** | จัดการรายการครุภัณฑ์แต่ละชิ้น (ราคา, วันที่จัดซื้อ, รายละเอียด, ผูกกับห้องพักและหมวดหมู่) รองรับการ **แนบและพรีวิวรูปภาพครุภัณฑ์** พร้อมค้นหาสิ่งอำนวยความสะดวกแยกตามหมายเลขห้อง |
| **4** | 👤 **Tenant Registry (`USER`)** | จัดการทะเบียนประวัติผู้เช่า (รหัสผู้เช่า, ชื่อ-นามสกุล, เลขบัตรประชาชน 13 หลัก, เบอร์โทรศัพท์, ที่อยู่, วันที่ลงทะเบียน และ **รูปถ่ายโปรไฟล์ผู้เช่า**) พร้อมช่องค้นหาผู้เช่าตามชื่อ-นามสกุล |
| **5** | 📄 **Lease & Occupancy (`RENTAL`)** | จัดการสัญญาเช่าห้องพัก ผูกผู้เช่าเข้ากับห้องพัก กำหนดวันเริ่มสัญญา (`StartDate`) และวันสิ้นสุดสัญญา (`EndDate`) พร้อม **ซิงก์สถานะห้องพักอัตโนมัติ** (`IsVacant = 0` เมื่อเข้าพัก และ `IsVacant = 1` เมื่อสิ้นสุดสัญญา) |
| **6** | 💳 **Installment Payments (`RENTAL_PAYMENT`)** | บันทึกและแก้ไขข้อมูลการชำระค่าเช่ารายงวด ระบุเลขที่สัญญา งวดที่ชำระ (`InstallmentNo`) เดือน วันที่ชำระ และยอดเงิน ด้วยโครงสร้าง **Composite Primary Key** |
| **7** | 🔎 **Master–Detail History Search** | ค้นหาประวัติการเช่าและการชำระเงินตามชื่อผู้เช่า แสดงผลแบบ **2 ตารางเชื่อมโยงกัน (Master–Detail)**: คลิกเลือกสัญญาเช่าในตารางบนเพื่อดูรายละเอียดการชำระเงินรายงวดทั้งหมดของสัญญานั้นในตารางล่างทันที |

---

## 🛠️ Engineering & Database Highlights | จุดเด่นด้านสถาปัตยกรรมและฐานข้อมูล

- 🔒 **Centralized & Secure ADO.NET Layer (`DatabaseHelper.cs`):**
  - แยกเลเยอร์การติดต่อฐานข้อมูลออกจากโค้ด UI ประกอบด้วยเมธอดมาตรฐาน `ExecuteQuery` (`DataTable`), `ExecuteNonQuery`, `ExecuteScalar` และ `TestConnection`
  - ใช้ **Parameterized Queries (`SqlParameter`)** 100% ในทุกคำสั่ง `SELECT`, `INSERT`, `UPDATE`, `DELETE` เพื่อป้องกันช่องโหว่ **SQL Injection** และจัดการคืนทรัพยากร `SqlConnection` / `SqlCommand` อัตโนมัติด้วยบล็อก `using`
- 🗄️ **Normalized 6-Table SQL Server Schema (`create_database.sql`):**
  - ออกแบบตารางตามหลักความสัมพันธ์เชิงข้อมูล พร้อมกำหนด **Primary Key**, **Foreign Key**, **Composite Primary Key** `(RentalID, InstallmentNo)` สำหรับตารางงวดชำระเงิน
  - กำหนดกฎความคงสภาพของข้อมูล (**Referential Integrity Rules**) อย่างเหมาะสม:
    - `ON UPDATE CASCADE` เมื่อมีการแก้ไขรหัสหลักที่อ้างอิง
    - `ON DELETE CASCADE` บน `RENTAL_PAYMENT` เพื่อลบรายการงวดชำระที่ผูกกับสัญญาเช่าอัตโนมัติ
    - `ON DELETE SET NULL` บน `FACILITY.RoomNo` เพื่อรักษาข้อมูลทรัพย์สิน/ครุภัณฑ์ไว้ในคลังแม้มีการลบข้อมูลห้องพัก
- 🖼️ **Dynamic Form Sync & Image Preview:**
  - รีเฟรชข้อมูล `ComboBox` อ้างอิงข้ามแท็บอัตโนมัติเมื่อสลับโมดูล (`TabControlMain_SelectedIndexChanged`) พร้อมระบบพรีวิวรูปภาพผ่าน `PictureBox` และตรวจสอบความถูกต้องของข้อมูลก่อนบันทึกทุกครั้ง

---

## 🗄️ Relational Database Schema (ER Diagram) | แผนภาพฐานข้อมูล 6 ตาราง

```mermaid
erDiagram
    ROOM ||--o{ FACILITY : "contains"
    FACILITY_TYPE ||--o{ FACILITY : "categorizes"
    ROOM ||--o{ RENTAL : "leased_in"
    USER ||--o{ RENTAL : "signs"
    RENTAL ||--o{ RENTAL_PAYMENT : "paid_by_installment"

    ROOM {
        VARCHAR RoomNo PK
        INT Floor
        BIT IsVacant "1 = Vacant, 0 = Occupied"
    }
    FACILITY_TYPE {
        VARCHAR TypeID PK
        NVARCHAR TypeName
        NVARCHAR OtherDetails
    }
    FACILITY {
        VARCHAR FacilityID PK
        NVARCHAR FacilityName
        DECIMAL Price
        VARCHAR Image
        DATE PurchaseDate
        NVARCHAR OtherDetails
        VARCHAR TypeID FK
        VARCHAR RoomNo FK "Nullable (ON DELETE SET NULL)"
    }
    USER {
        VARCHAR UserID PK
        NVARCHAR FirstName
        NVARCHAR LastName
        VARCHAR CitizenID "13-digit National ID"
        VARCHAR Phone
        NVARCHAR Address
        VARCHAR ProfileImage
        DATE RegisterDate
    }
    RENTAL {
        VARCHAR RentalID PK
        VARCHAR RoomNo FK
        VARCHAR UserID FK
        DATE StartDate
        DATE EndDate "Nullable"
    }
    RENTAL_PAYMENT {
        VARCHAR RentalID PK,FK "Composite PK"
        INT InstallmentNo PK "Composite PK"
        INT InstallmentMonth
        DATE PaymentYear
        DECIMAL AmountPaid
    }
```

---

## 📂 Repository Structure | โครงสร้างไฟล์ในโปรเจกต์

```text
RP-Apartment-Management-System/
└── 📁 Project/
    ├── create_database.sql                         # สคริปต์ T-SQL สร้างฐานข้อมูล RPApartmentDB (6 ตาราง + ข้อมูลตัวอย่างเริ่มต้น)
    └── 📁 WindowsFormsApp1/
        ├── WindowsFormsApp1.slnx                   # ไฟล์ Visual Studio Solution
        └── 📁 WindowsFormsApp1/
            ├── Program.cs                          # จุดเริ่มต้นการทำงานของแอปพลิเคชัน (Application Entry Point)
            ├── DatabaseHelper.cs                   # คลาสกลางจัดการ SqlConnection & Parameterized ADO.NET Queries
            ├── Form1.cs                            # ลอจิกหลักทั้ง 7 โมดูล, Event Handlers, Validation & Master-Detail Search
            ├── Form1.Designer.cs                   # โครงสร้างองค์ประกอบหน้าจอ WinForms UI ทั้ง 7 แท็บ
            ├── Form1.resx                          # ไฟล์ทรัพยากรประจำฟอร์ม
            ├── App.config                          # ไฟล์ตั้งค่า .NET Runtime และ Connection String
            ├── WindowsFormsApp1.csproj             # ไฟล์โปรเจกต์ C# (.NET Framework 4.7.2)
            └── 📁 Properties/                      # ข้อมูล Assembly, Settings และ Resources
```

---

## 🚀 Getting Started | การติดตั้งและรันโปรแกรม

### 1. Prerequisites (สิ่งที่ต้องมีในเครื่อง)
- ระบบปฏิบัติการ **Windows 10 / Windows 11**
- **Microsoft SQL Server** หรือ **SQL Server Express (`SQLEXPRESS`)** พร้อมเครื่องมือ **SQL Server Management Studio (SSMS)**
- **Visual Studio 2019 / 2022+** (ติดตั้ง Workload: *.NET desktop development* รองรับ `.NET Framework 4.7.2`)

### 2. Database Setup (การเตรียมฐานข้อมูล)
1. โคลนโปรเจกต์ลงเครื่อง:
   ```powershell
   git clone https://github.com/pingmypoo/RP-Apartment-Management-System.git
   ```
2. เปิดโปรแกรม **SSMS** เชื่อมต่อไปยัง SQL Server ของเครื่องคุณ
3. เปิดไฟล์ **`Project/create_database.sql`** แล้วกด **Execute (`F5`)** — สคริปต์จะสร้างฐานข้อมูล `RPApartmentDB` พร้อมตารางทั้ง 6 ตาราง ความสัมพันธ์ PK/FK และข้อมูลตัวอย่างเริ่มต้นให้อัตโนมัติ

### 3. Configure Connection & Run (การตั้งค่าเชื่อมต่อและเปิดใช้งาน)
1. เปิดไฟล์โซลูชัน **`Project/WindowsFormsApp1/WindowsFormsApp1.slnx`** (หรือ `WindowsFormsApp1.csproj`) ด้วย **Visual Studio**
2. ตั้งค่าชื่อ SQL Server Instance ของเครื่องคุณในไฟล์ **`App.config`** (หรือใน `DatabaseHelper.cs`):
   ```xml
   <configuration>
     <connectionStrings>
       <add name="RPApartmentDB"
            connectionString="Server=.\SQLEXPRESS;Database=RPApartmentDB;Integrated Security=True;Encrypt=False;" />
     </connectionStrings>
   </configuration>
   ```
3. กด **`Start (F5)`** ใน Visual Studio เพื่อคอมไพล์และรันโปรแกรม (มุมบนของหน้าต่างจะขึ้นสถานะ `● Database: Connected` เมื่อเชื่อมต่อฐานข้อมูลสำเร็จ)

---

## 👨‍💻 Author | ผู้พัฒนา

**Chatmongkhon Kan (ฉัตรมงคล คาน)**  
🎓 B.Sc. in Information Technology — Udon Thani Rajabhat University (UDRU)

<p>
  <a href="https://pingmypoo.github.io" target="_blank">
    <img src="https://img.shields.io/badge/Portfolio-pingmypoo.github.io-10b981?style=flat-square&logo=google-chrome&logoColor=white" alt="Portfolio" />
  </a>
  <a href="https://github.com/pingmypoo" target="_blank">
    <img src="https://img.shields.io/badge/GitHub-@pingmypoo-181717?style=flat-square&logo=github&logoColor=white" alt="GitHub" />
  </a>
  <a href="mailto:Chatmongkhon.kan@gmail.com">
    <img src="https://img.shields.io/badge/Email-Chatmongkhon.kan%40gmail.com-EA4335?style=flat-square&logo=gmail&logoColor=white" alt="Email" />
  </a>
</p>
