# Fokozottan védett állatok – REST API + konzol kliens (+ WPF függelék)

Saját jegyzet. Végigvezet a teljes megoldáson a csomagok telepítésétől a működő, egymással kommunikáló API-ig és konzolos kliensig.

A kódrészletek szándékosan rövidek (legfeljebb 10 sor). Nem egész fájlok, hanem a lényeges darabok, amelyeket a magyarázat alapján kell összerakni.

---

## 0. Gyors útvonal a dolgozathoz (ellenőrzőlista)

1. Solution + két projekt: ASP.NET Core Web API (controllerekkel) és Console App.
2. Az API projektbe: Swagger UI csomag, a CSV bemásolása egy `Source` mappába, „Copy to output directory” beállítás.
3. Modell osztály (`Animal`), tároló interfész (`IDataStore`), tároló osztály (`DataStore`, belül `Dictionary`).
4. `Program.cs`: CSV beolvasása induláskor, a tároló regisztrálása singletonként, Swagger UI bekapcsolása.
5. Controller a 8 végponttal, a feladatban megadott útvonalakkal (betűre pontosan!).
6. Tesztelés Swagger UI-ban: a 427-es és 428-as évszám javítása (PUT), a 3 hiányzó gyűrűsféreg felvitele (POST).
7. Konzol kliens: `ApiHandler` osztály `HttpClient`-tel, JSON visszaalakítás, majd a 3/a–3/e feladatok a `Program.cs`-ben.
8. Futtatás: előbb az API induljon, utána a kliens (vagy mindkettő egyszerre, többprojektes indítással).

---

## 1. A feladat áttekintése

A `vedett.csv` pontosvesszővel tagolt, UTF-8 kódolású fájl, az első sorában fejléc van (`ID;Név;Érték;Év;Kategória`). Ezt a fejlécet beolvasáskor át kell ugrani.

Az **Érték** oszlop a feladatleírás szerint szöveg, a fájlban viszont csak számjegyek vannak (pl. `50000`). Ezért a modellben `string`-ként tároljuk, és ahol számolni kell vele (legnagyobb érték), ott a kliens alakítja számmá.

A megoldás két (a 4. feladattal három) külön programból áll. Az API az egyetlen, amely a CSV-t olvassa; a kliensek **kizárólag HTTP kéréseken keresztül** jutnak az adatokhoz. Ezt a feladat kifejezetten kéri („az API végpontok használatával”).

![A megoldás felépítése](img/architektura.png)

### A kért végpontok

| Metódus | Útvonal | Mit csinál | Sikeres válasz | Hibás eset |
|---|---|---|---|---|
| GET | /api/animals | összes állat | 200 + lista | – |
| GET | /api/animalsById/{id} | egy állat ID alapján | 200 + objektum | 404 |
| GET | /api/animalsByYear/{year} | adott évben védetté nyilvánítottak | 200 + lista | 404, ha nincs |
| GET | /api/categories | kategóriák ábécérendben, ismétlés nélkül | 200 + szöveglista | 404, ha üres |
| GET | /api/animalsByCategory/{category} | adott kategória állatai | 200 + lista | 404, ha nincs |
| POST | /api/animals | új állat, az ID-t a szerver adja | 200 + az új objektum | 400 rossz törzsnél |
| PUT | /api/animals/{id} | meglévő állat frissítése | 200 + objektum | 400 / 404 |
| DELETE | /api/animals/{id} | állat törlése | 204 (nincs törzs) | 404 |

Az útvonalakat betűre pontosan úgy kell megírni, ahogy a feladat kéri (kis- és nagybetű, `animalsById`, nem `animals/{id}` a lekérdezésnél). Az ASP.NET Core útvonal-illesztése egyébként nem érzékeny a kis- és nagybetűre, de a dolgozatban az egyezés a biztos.

### Fogalmak röviden

- **REST API**: HTTP-n elérhető szolgáltatás, ahol az URL azonosítja az erőforrást (pl. állatok), a HTTP metódus pedig a műveletet.
- **GET** lekérdez, **POST** újat hoz létre, **PUT** meglévőt felülír, **DELETE** töröl.
- **JSON**: az adatcsere formátuma. Az ASP.NET Core a C# objektumokat automatikusan JSON-ná alakítja, a property-neveket *camelCase*-re váltva (`Name` → `name`).
- **Controller**: osztály, amelynek metódusai (action-ök) a végpontok. Attribútumokkal (`[HttpGet]` stb.) kötjük őket útvonalhoz.
- **Dependency Injection (DI)**: a keretrendszer adja át a controllernek a szükséges objektumokat (itt a tárolót), nem a controller hozza létre őket.
- **Singleton**: egyetlen példány él az alkalmazás teljes futása alatt. Ezért marad meg a memóriában a POST-tal felvett állat a következő kérésig.
- **Státuszkódok**: 200 OK, 201 Created, 204 No Content, 400 Bad Request, 404 Not Found, 500 szerverhiba.

---

## 2. Solution és projektek létrehozása

### IDE-ből (Visual Studio / Rider)

- **Visual Studio**: *Create a new project* → „ASP.NET Core Web API” sablon. A projekt neve legyen pl. `VedettAllatok_VB_API`, a solution neve `VedettAllatok_VB`.
- A *Additional information* ablakban: Framework = a legújabb telepített .NET; **Use controllers** legyen bepipálva; **Enable OpenAPI support** legyen bepipálva.
- Ha a *Do not use top-level statements* be van pipálva, klasszikus `Program` osztály és `Main` metódus jön létre (az eredeti megoldás így készült). Mindkét forma jó.
- Utána a solutionre jobb klikk → *Add* → *New Project* → „Console App”, neve pl. `VedettAllatok_VB_Console`.
- **Rider**: *New Solution* → „ASP.NET Core Web Application”, típus: *Web API*, a „Use controllers” opció bekapcsolva; a konzol projektet a solutionre jobb klikk → *Add* → *New Project* → *Console Application* útvonalon adjuk hozzá.
- A sablon létrehoz egy minta `WeatherForecastController`-t és `WeatherForecast` osztályt: ezeket **töröld**, nem kellenek.

### Parancssorból (ha nincs kéznél az IDE varázslója)

A következő parancsokat a solution mappájában kell kiadni. A `--use-controllers` kapcsoló nélkül a sablon minimal API-t hozna létre controllerek nélkül.

```bash
dotnet new sln -n VedettAllatok_VB
dotnet new webapi --use-controllers -n VedettAllatok_VB_API
dotnet new console -n VedettAllatok_VB_Console
dotnet sln add VedettAllatok_VB_API/VedettAllatok_VB_API.csproj
dotnet sln add VedettAllatok_VB_Console/VedettAllatok_VB_Console.csproj
```

- A .NET 10-től a `dotnet new sln` alapból `.slnx` (XML alapú, rövid) solution fájlt készít, a régebbi `.sln` helyett. Mindkettőt megnyitja a VS és a Rider.
- A `--use-program-main` kapcsolóval (mindkét sablonnál) top-level statements helyett `Program` osztály és `Main` metódus jön létre.
- A webapi sablon alapból hozzáadja a `Microsoft.AspNetCore.OpenApi` csomagot, és a `Program.cs`-ben meghívja az `AddOpenApi()` / `MapOpenApi()` metódusokat.
- Az OpenAPI csak egy JSON leírást ad (`/openapi/v1.json`), **kattintható tesztfelületet nem**. Ehhez kell külön a Swagger UI csomag (következő fejezet).
- A sablon `launchSettings.json`-ban megadja a portokat; az eredeti megoldásban a `http` profil a `http://localhost:5135` címen fut. A kliensnek majd pontosan ezt a címet kell használnia.

---

## 3. NuGet csomagok

### Mire van szükség

- **Microsoft.AspNetCore.OpenApi** – az OpenAPI dokumentum előállítása (a sablon már tartalmazza).
- **Swashbuckle.AspNetCore.SwaggerUI** – a böngészős Swagger felület, amely az előbbi dokumentumot jeleníti meg. Ezt kell kézzel hozzáadni.
- A konzol kliensnek **nem kell** semmilyen külön csomag: a `HttpClient` és a `System.Text.Json` a .NET része.
- **Microsoft.VisualStudio.Web.CodeGeneration.Design** – csak akkor kerül be, ha az IDE „scaffold” varázslójával generáltatsz controllert. Kézzel megírt controllerhez nem kell (lásd lent).

Telepítés IDE-ből: projektre jobb klikk → *Manage NuGet Packages* (VS) vagy *Manage NuGet Packages* / NuGet ablak (Rider) → keresés a pontos névre → *Install*. Parancssorból az API projekt mappájában:

```bash
dotnet add package Swashbuckle.AspNetCore.SwaggerUI
```

- A parancs a legfrissebb stabil verziót teszi be, és beírja a `.csproj` fájlba egy `PackageReference` sorként.
- Ha a gépen nincs internet a dolgozat alatt, a csomag a helyi NuGet gyorsítótárból is települhet, ha korábban már le volt töltve ugyanaz a verzió.
- Fontos a pontos név: a `Swashbuckle.AspNetCore` (végződés nélkül) a teljes, régi Swagger generátort is behozza; nekünk csak a **SwaggerUI** rész kell, mert a dokumentumot a beépített OpenAPI állítja elő.
- Telepítés után a projekt újrafordítása (*Build*) után válik elérhetővé a `UseSwaggerUI` bővítő metódus.
- A verziószámnak a .NET verzióhoz kell illeszkednie: .NET 11-hez a 11.x csomagok valók.

### Scaffold hiba .NET 11 preview alatt (csak ha varázslóval generálsz)

Az eredeti megoldásban a controller-generáló eszköz előzetes (preview) verziója rossz mappában kereste a saját fájljait, ezért a `.csproj` végére egy ideiglenes javító build-lépés került. Ha a dolgozatban is varázslóval generálnál és ugyanez a hiba jön elő, ez a lépés segít:

```xml
<Target Name="FixCodeGenToolAssets" BeforeTargets="EvaluateProjectInfoForCodeGeneration"
        Condition="'$(CodeGenerationTargetLocation)' != ''">
    <ItemGroup>
        <_CodeGenToolAsset Include="$(CodeGenerationTargetLocation)/toolassets/net11.0/**" />
    </ItemGroup>
    <Copy SourceFiles="@(_CodeGenToolAsset)" SkipUnchangedFiles="true"
          DestinationFolder="$(CodeGenerationTargetLocation)/toolassets/net9.0/%(RecursiveDir)" />
</Target>
```

- A lépés annyit csinál, hogy a `net11.0` mappa tartalmát átmásolja oda, ahol az eszköz keresi (`net9.0`).
- **Egyszerűbb út**: ne generáltass, hanem a `Controllers` mappába adj hozzá egy sima osztályt (*Add* → *Class*), és írd meg kézzel. A controller rövid, a jegyzetben minden része megvan.
- Kézi controllerhez a CodeGeneration csomag sem kell, a `.csproj` tisztább marad.
- Ha a varázsló hibát ír ki, ne töltsd vele az időt: a kézi út biztosan működik.
- A hibának semmi köze a futó alkalmazáshoz, csak a kódgeneráló eszközt érinti.

---

## 4. A CSV fájl bevitele a projektbe

1. Hozz létre az API projektben egy `Source` mappát, és másold bele a `vedett.csv`-t.
2. A fájl tulajdonságainál állítsd be: *Copy to output directory* = **Copy if newer** (VS: Properties ablak; Rider: jobb klikk → Properties).
3. Ez a `.csproj`-ba az alábbi bejegyzést írja (kézzel is beírható):

```xml
<ItemGroup>
  <None Update="Source\vedett.csv">
    <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
  </None>
</ItemGroup>
```

- A beállítás miatt fordításkor a fájl a `bin/Debug/net11.0/Source/` mappába is átmásolódik, a program mellé.
- Az eredeti megoldás a relatív `"Source/vedett.csv"` útvonalat használja. Ez az aktuális munkakönyvtárhoz képest értendő, ami IDE-ből indítva általában a projekt mappája, így ott is megtalálja.
- Biztosabb az `AppContext.BaseDirectory` (a futó program mappája) használata, mert az mindig a `bin/...` mappára mutat, ahová a fájl a fenti beállítás miatt bekerül. Így bárhonnan indítod, megtalálja.
- A fájl UTF-8 kódolású; a `File.ReadAllLines` alapból UTF-8-ként olvas, így az ékezetek rendben lesznek.
- Ha a fájlt nem találja, a program induláskor `FileNotFoundException`-nel áll le – ilyenkor az útvonal vagy a másolási beállítás a hibás.

---

## 5. A modell: `Animal` osztály

Az API projektben hozz létre egy `Model` mappát. Az osztály a CSV egy sorát írja le, öt tulajdonsággal. Az angol nevek (`Name`, `Value` stb.) szándékosak: a JSON-ban ezekből lesz `name`, `value` stb.

```csharp
public class Animal
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Value { get; set; }
    public int Year { get; set; }
    public string Category { get; set; }
}
```

- A tulajdonságoknak **publikusnak** és `{ get; set; }`-esnek kell lenniük, különben a JSON átalakítás nem látja vagy nem tudja írni őket.
- Az `Id` írható (`set`), mert POST-nál a controller utólag állítja be az új azonosítót.
- A `Value` `string`, mert a feladat szerint az érték szöveg (és a felvitt adatoknál megjelenhet „Ft” is).
- A bekapcsolt *nullable* beállítás miatt a fordító figyelmeztethet, hogy a `string` tulajdonságok nincsenek inicializálva. Ezt a konstruktor oldja meg (lásd alább); figyelmeztetés esetén sem hiba.
- A mappa miatt a névtér `VedettAllatok_VB_API.Model` lesz; ezt a többi fájlban `using`-gal kell behúzni.

Az osztályba (a tulajdonságok elé) kerül egy konstruktor is, hogy beolvasáskor egy sorban létre lehessen hozni az objektumot:

```csharp
public Animal(int id, string name, string value, int year, string category)
{
    Id = id;
    Name = name;
    Value = value;
    Year = year;
    Category = category;
}
```

- Mivel csak ez az egy konstruktor van (paraméter nélküli nincs), a JSON-ból való visszaalakításnál (POST, PUT törzse) a `System.Text.Json` **ezt a konstruktort hívja meg**.
- Ehhez a paraméterek neveinek meg kell egyezniük a tulajdonságok neveivel (kis- és nagybetűtől eltekintve): `id` ↔ `Id`, `name` ↔ `Name` stb. Ha eltérnek, a kérés hibát ad.
- Ha a JSON-ban hiányzik egy érték (pl. POST-nál az `id`), a paraméter az alapértékét kapja (`0`), ami nálunk jó, mert az ID-t úgyis a szerver állítja be.
- Alternatíva: konstruktor nélkül, csak tulajdonságokkal is működik; ekkor a beolvasásnál objektum-inicializálót kell használni.
- A `[ApiController]` attribútum miatt egy nem nullázható `string` mező (pl. `name`) hiánya a törzsben automatikusan 400-as hibát ad, saját ellenőrzés nélkül.

---

## 6. Tároló interfész: `IItemStore<T>` és `IDataStore`

A controller nem közvetlenül a `Dictionary`-vel dolgozik, hanem egy interfészen keresztül. Így a DI-ben az interfészt regisztráljuk, és a tárolás módja később cserélhető (pl. adatbázisra) a controller módosítása nélkül.

```csharp
public interface IItemStore<T>
{
    IEnumerable<T> GetAll();
    bool Delete(T item);
    bool Update(T item);
    bool Add(T item);
}

public interface IDataStore : IItemStore<Animal> { }
```

- Az `IItemStore<T>` általános (generikus) CRUD-szerződés: bármilyen típusra használható.
- Az `IDataStore` ezt konkrétan az `Animal` típusra rögzíti, és üres törzsű, mert nem ad hozzá új metódust.
- A `bool` visszatérési érték jelzi, hogy sikerült-e a művelet (pl. létezett-e a frissítendő elem). A controller ebből dönti el, hogy 200-at vagy 404-et adjon.
- Lekérdező műveletből csak egy kell (`GetAll`), a szűréseket a controller LINQ-val végzi rajta.
- A két interfész lehet egy fájlban (`IDataStore.cs`), a `Model` mappában.

---

## 7. Tároló osztály: `DataStore`

Az adatok egy `Dictionary<int, Animal>`-ben vannak, ahol a kulcs az állat azonosítója. Így ID alapján gyors a keresés, és nem kerülhet be két azonos ID.

```csharp
public class DataStore : IDataStore
{
    private readonly Dictionary<int, Animal> _animals = new();

    public IEnumerable<Animal> GetAll()
    {
        return _animals.Values;
    }
```

- A `readonly` csak azt jelenti, hogy a mezőhöz nem lehet másik szótárt rendelni; a szótár tartalma attól még változhat.
- A `new()` a C# rövidített példányosítása: a típus a mező deklarációjából derül ki.
- A `GetAll` a szótár értékeit (`Values`) adja vissza, ez `IEnumerable<Animal>`-ként kezelhető.
- A beolvasó metódus nincs az interfészben, mert csak induláskor egyszer használjuk, a `Program.cs`-ből, a konkrét osztályon keresztül.
- Az osztály a következő metódusokkal folytatódik (beolvasás, hozzáadás, frissítés, törlés).

### Beolvasás

A metódus a fájl sorait kapja (a fejléc nélkül), és mindegyiket pontosvessző mentén darabolja. Az eredeti megoldás minden mezőt külön változóba tesz; itt egy tömörebb, ugyanazt csináló változat látható:

```csharp
public void LoadDataFromFile(IEnumerable<string> dataLines)
{
    foreach (string dataLine in dataLines)
    {
        string[] d = dataLine.Split(';');
        int id = int.Parse(d[0]);
        _animals.Add(id, new Animal(id, d[1], d[2], int.Parse(d[3]), d[4]));
    }
}
```

- Oszlopsorrend: 0 = ID, 1 = Név, 2 = Érték, 3 = Év, 4 = Kategória. A számot váró oszlopokat (`ID`, `Év`) `int.Parse`-szal alakítjuk.
- A fejléc átugrását a hívó végzi (`Skip(1)`), különben az `int.Parse("ID")` kivételt dobna.
- Ha a fájl végén üres sor lenne, azt is ki kell szűrni (pl. `Where(x => x.Length > 0)`), mert az is kivételt okozna. Ennél a fájlnál nincs ilyen.
- A `Dictionary.Add` kivételt dob, ha a kulcs már létezik – ez a beolvasásnál hasznos, mert azonnal kiderülne egy duplikált ID.
- Ha a dolgozatban más a fájl (pl. vessző az elválasztó vagy más az oszlopsorrend), csak a `Split` karakterét és az indexeket kell módosítani.

### Hozzáadás

```csharp
public bool Add(Animal item)
{
    if (_animals.ContainsKey(item.Id)) return false;
    _animals.Add(item.Id, item);
    return true;
}
```

- Ha már van ilyen ID, nem írjuk felül, hanem `false`-szal jelezzük a hibát.
- A `ContainsKey` ellenőrzés nélkül a `Dictionary.Add` kivételt dobna azonos kulcsnál, ami 500-as szerverhibát eredményezne.
- Az új ID-t nem itt, hanem a controllerben számoljuk ki (legnagyobb ID + 1), ezért itt elvileg nem lehet ütközés.
- Az eredeti megoldás ugyanígy működik, csak kapcsos zárójeles `if` blokkal.
- A frissítés és a törlés ugyanerre a mintára épül, csak fordított ellenőrzéssel: ott akkor hiba, ha **nincs** ilyen kulcs.

### Frissítés és törlés

```csharp
public bool Update(Animal item)
{
    if (!_animals.ContainsKey(item.Id)) return false;
    _animals[item.Id] = item;
    return true;
}

public bool Delete(Animal item) => _animals.Remove(item.Id);
```

- A frissítés az indexelővel (`_animals[kulcs] = érték`) a teljes objektumot lecseréli az újra.
- A `Dictionary.Remove` maga is `bool`-t ad vissza (sikerült-e törölni), ezért a törlés egy sorban megírható. Az eredeti megoldás ugyanezt `ContainsKey` + `Remove` párossal teszi.
- A `=>` (expression-bodied member) egy kifejezésből álló metódus rövid írásmódja; ugyanaz, mint egy `{ return ...; }` törzs.
- A szótár nem szálbiztos; iskolai feladatnál ez nem gond, éles rendszerben `ConcurrentDictionary` vagy zárolás kellene.
- Ezzel a tároló kész; a következő lépés, hogy induláskor feltöltsük és átadjuk a DI-nek.

---

## 8. Az API `Program.cs` fájlja

A `Program.cs` két részből áll: a `builder.Build()` előtt a **szolgáltatásokat** regisztráljuk, utána a **kérésfeldolgozó láncot (pipeline)** állítjuk össze. A sorrend számít.

```csharp
WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddOpenApi();

DataStore dataStore = new();
string csvPath = Path.Combine(AppContext.BaseDirectory, "Source", "vedett.csv");
dataStore.LoadDataFromFile(File.ReadAllLines(csvPath).Skip(1));
builder.Services.AddSingleton<IDataStore>(dataStore);
```

- Kell hozzá: `using VedettAllatok_VB_API.Model;` a fájl elején (a `Skip` a LINQ része, az implicit usingok miatt külön nem kell).
- Az `AddControllers()` nélkül a controllerek nem működnek; az `AddOpenApi()` az OpenAPI leíráshoz kell.
- Az `AddSingleton<IDataStore>(dataStore)` azt mondja: „ha valaki `IDataStore`-t kér, mindig ezt az egy, már feltöltött példányt kapja”. Így a POST/PUT/DELETE módosítások megmaradnak a következő kérésekig (amíg az API fut).
- Ha `AddScoped`-ot vagy `AddTransient`-et használnánk, minden kérésre új, üres tároló jönne létre, és elvesznének az adatok – ez gyakori hiba.
- Az eredeti megoldás `"Source/vedett.csv"` relatív útvonallal olvas, és még egy `ConfigureHttpJsonOptions` sort is tartalmaz. Ez utóbbi csak minimal API végpontokra hat, controllerekre nem (azokat az `AddControllers().AddJsonOptions(...)` állítaná), ezért elhagyható.

A pipeline része:

```csharp
WebApplication app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(x => x.SwaggerEndpoint("/openapi/v1.json", "Védett Állatok API v1"));
}
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
```

- A `MapOpenApi()` teszi elérhetővé a `/openapi/v1.json` leírást; a `UseSwaggerUI` erre a címre mutatva felépíti a böngészős felületet a `/swagger` címen.
- Mindkettő csak fejlesztői környezetben fut (`IsDevelopment`), amit a `launchSettings.json` állít be (`ASPNETCORE_ENVIRONMENT = Development`).
- A `MapControllers()` köti be az attribútumokkal megjelölt controller-végpontokat; nélküle minden kérés 404-et adna.
- Az `UseHttpsRedirection` a `http` profilban figyelmeztetést írhat ki (nincs HTTPS port), de működik; ha zavar, törölhető. Az `UseAuthorization` a sablonból maradt, itt nincs szerepe.
- Az `app.Run()` blokkolva futtatja a szervert; utána írt kód nem fut le, amíg a szerver le nem áll.

### `launchSettings.json` – port és automatikus Swagger megnyitás

A `Properties/launchSettings.json` határozza meg, milyen címen indul az API. A kliensekben használt címnek (`http://localhost:5135`) egyeznie kell az itt megadottal. Kényelmes, ha indításkor a böngésző rögtön a Swagger oldalt nyitja meg:

```json
"http": {
  "commandName": "Project",
  "launchBrowser": true,
  "launchUrl": "swagger",
  "applicationUrl": "http://localhost:5135",
  "environmentVariables": { "ASPNETCORE_ENVIRONMENT": "Development" }
}
```

- Az eredeti megoldásban `launchBrowser` értéke `false`, ezért ott kézzel kell megnyitni a `http://localhost:5135/swagger` címet.
- A portszámot a sablon véletlenszerűen választja, ezért a dolgozatban **mindig nézd meg** a saját fájlodban, és a kliensbe azt írd.
- A `https` profil két címet ad meg (HTTPS és HTTP); a klienshez egyszerűbb a `http` profil és a `http://` cím.
- IDE-ben a futtatás gomb melletti legördülőben választható a profil (`http` / `https`).
- Ha a port foglalt (pl. fut még egy korábbi példány), az API nem indul el – ilyenkor az előző futást le kell állítani.

---

## 9. A controller: `AnimalController`

A `Controllers` mappába kerül. Az osztályszintű `[Route("api/")]` minden végpont elé odateszi az `api/` előtagot, így a metódusokon már csak a végpont saját nevét kell megadni.

```csharp
[Route("api/")]
[ApiController]
public class AnimalController : ControllerBase
{
    private readonly IDataStore _dataStore;

    public AnimalController(IDataStore dataStore)
    {
        _dataStore = dataStore;
    }
```

- Kell hozzá: `using Microsoft.AspNetCore.Mvc;` és `using VedettAllatok_VB_API.Model;`.
- A `ControllerBase` adja a `Ok()`, `NotFound()`, `BadRequest()`, `NoContent()` segédmetódusokat; nézetek nélküli API-hoz ez kell, nem a `Controller`.
- Az `[ApiController]` attribútum: automatikus 400-as választ ad hibás törzsre, és a komplex típusú paramétereket alapból a kérés törzséből veszi.
- A konstruktor paraméterét a DI tölti ki a `Program.cs`-ben regisztrált singletonnal. Ezt nevezzük konstruktoros injektálásnak.
- Az eredeti megoldás `?? throw new ArgumentNullException(...)` ellenőrzést is tesz ide; ez óvatossági lépés, a DI a gyakorlatban nem ad `null`-t.

### GET – összes állat és egy állat ID alapján

```csharp
[HttpGet("animals")]
public IEnumerable<Animal> Get() => _dataStore.GetAll();

[HttpGet("animalsById/{id}")]
public IActionResult Get(int id)
{
    Animal? animal = Get().FirstOrDefault(x => x.Id == id);
    return animal == null ? NotFound() : Ok(animal);
}
```

- Az útvonalban a `{id}` útvonal-paraméter; a keretrendszer a **metódus azonos nevű paraméterébe** teszi, és mivel az `int`, át is alakítja. Nem szám esetén 400-at ad.
- Az első metódus közvetlenül egy gyűjteményt ad vissza: ilyenkor mindig 200 OK a válasz, a lista JSON tömbként megy ki.
- A második `IActionResult`-ot ad vissza, mert két különböző válasz lehetséges: 200 az objektummal, vagy 404.
- A `FirstOrDefault` az első egyező elemet adja, vagy `null`-t, ha nincs; az `Animal?` jelzi, hogy a változó lehet `null`.
- A paraméter nélküli `Get()`-et a többi végpont belső segédként is használja, így minden lekérdezés ugyanabból a forrásból dolgozik.

### GET – szűrés év szerint

```csharp
[HttpGet("animalsByYear/{year}")]
public IActionResult GetByYear(int year)
{
    IEnumerable<Animal> animals = Get().Where(x => x.Year == year);
    if (!animals.Any())
        return NotFound("No animals recorded in that year.");
    return Ok(animals);
}
```

- A `Where` a feltételnek megfelelő elemeket adja vissza; az `Any()` megmondja, van-e legalább egy.
- Üres eredménynél a megoldás 404-et ad üzenettel; elfogadható lenne az üres lista 200-zal is, de akkor a kliensnek az üres listát kell kezelnie.
- A `NotFound("szöveg")` a szöveget a válasz törzsébe teszi, így Swaggerben látszik a hiba oka.
- A kliens ezt a 404-et `null`-ként kezeli majd, és kiírja, hogy abban az évben nem volt védetté nyilvánítás.
- Ugyanez a minta (szűrés → üres? → 404 : 200) ismétlődik a kategóriánál is.

### GET – kategóriák ábécérendben

```csharp
[HttpGet("categories")]
public IActionResult GetCategories()
{
    IEnumerable<string> categories = Get()
        .Select(x => x.Category)
        .Distinct()
        .OrderBy(x => x);
    return categories.Any() ? Ok(categories) : NotFound("No categories recorded.");
}
```

- A `Select` minden állatból csak a kategóriát veszi ki (vetítés), a `Distinct` kiszűri az ismétlődést, az `OrderBy` ábécérendbe teszi.
- A szöveges `OrderBy` az aktuális nyelvi beállítás (kultúra) szerint rendez, ezért magyar Windows alatt az ékezetes kezdőbetűk (pl. „ízeltlábúak”) a helyükre kerülnek.
- Az eredmény JSON-ban egy szövegtömb lesz, pl. `["emlősök","halak",...]`.
- Ennél a CSV-nél 8 kategória van; a 3 gyűrűsféreg felvitele után 9 lesz.
- A kliensben a 3/d feladat (vesszővel elválasztva kiírni) és a 3/e feladat (darabszám kategóriánként) is erre a végpontra épül.

### GET – állatok kategória szerint

```csharp
[HttpGet("animalsByCategory/{category}")]
public IActionResult AnimalsByCategory(string category)
{
    IEnumerable<Animal> animals = Get().Where(x => x.Category == category);
    if (!animals.Any())
        return NotFound("No animals recorded with such category");
    return Ok(animals);
}
```

- A kategória szöveges útvonal-paraméter; az ékezetes vagy szóközt tartalmazó nevet a kliens URL-kódolva küldi (pl. `%C3%A9`), a keretrendszer ezt automatikusan visszaalakítja.
- Az `==` összehasonlítás kis- és nagybetű-érzékeny; ha a dolgozat ezt nem kéri, így hagyható. Érzéketlenhez: `string.Equals(a, b, StringComparison.OrdinalIgnoreCase)`.
- A végpont a WPF részben is kell (kategória kiválasztása után a hozzá tartozó állatok listája).
- Swaggerben a mezőbe simán, ékezettel írható be a kategória, a felület maga kódolja.
- A négy szűrő végpont után jönnek a módosító műveletek (POST, PUT, DELETE).

### POST – új állat felvitele

```csharp
[HttpPost("animals")]
public IActionResult Post([FromBody] Animal value)
{
    value.Id = Get().Max(x => x.Id) + 1;
    _dataStore.Add(value);
    return Ok(value);
}
```

- A `[FromBody]` jelzi, hogy a paraméter a kérés JSON törzséből jön (az `[ApiController]` miatt ez alapból is így lenne).
- A feladat szerint az ID-t a szerver generálja: a legnagyobb meglévő ID + 1. Amit a kliens az `id` mezőbe küld, azt felülírjuk.
- Üres tárolónál a `Max` kivételt dobna; ha ez előfordulhat, használd: `Get().Select(x => x.Id).DefaultIfEmpty(0).Max() + 1`.
- A válasz 200 OK a létrehozott objektummal (benne az új ID-vel). REST szerint szebb lenne a 201 Created (`CreatedAtAction(...)`), de a feladat nem kéri.
- Az adat csak a memóriában tárolódik: az API újraindításakor elveszik, és újra a CSV tartalma töltődik be. A feladat fájlba írást nem kér.

### PUT – meglévő állat frissítése

```csharp
[HttpPut("animals/{id}")]
public IActionResult Put(int id, [FromBody] Animal value)
{
    if (id != value.Id)
        return BadRequest("May not change the ID of an animal.");
    return _dataStore.Update(value) ? Ok(value) : NotFound("No such animal with that ID.");
}
```

- Két helyről jön adat: az `id` az URL-ből, a teljes állat a törzsből. Az eredeti megoldás megköveteli, hogy a kettő egyezzen, különben 400-at ad.
- Ezért PUT-nál a törzsben is szerepelnie kell a helyes `id`-nek (lásd a tesztelési példát lent).
- Elfogadott másik megoldás: az ellenőrzés helyett `value.Id = id;` sorral az URL-beli ID-t írjuk a törzsbe, így a kliensnek nem kell küldenie.
- A `Update` `false`-t ad, ha nincs ilyen ID; ilyenkor 404.
- A PUT mindig a teljes objektumot cseréli; ha valamelyik mező kimarad a törzsből, az üres/alapérték lesz (részleges módosításra a PATCH való, de az itt nem kell).

### DELETE – törlés

```csharp
[HttpDelete("animals/{id}")]
public IActionResult Delete(int id)
{
    Animal? animal = Get().FirstOrDefault(x => x.Id == id);
    if (animal == null)
        return NotFound("No such animal with that ID");
    _dataStore.Delete(animal);
    return NoContent();
}
```

- Előbb megkeressük az objektumot, mert a tároló `Delete` metódusa `Animal`-t vár, nem ID-t.
- Sikeres törlésnél a szokásos válasz a **204 No Content**: nincs törzs, csak a státusz jelzi a sikert.
- Ha nincs ilyen állat, 404.
- Egymás után kétszer ugyanazt törölve az első 204, a második 404 – jó gyors teszt.
- Ezzel mind a 8 végpont kész; a következő lépés a kipróbálás.

---

## 10. Tesztelés Swagger UI-ban (és `.http` fájllal)

Indítsd el az API-t, és nyisd meg a `http://localhost:5135/swagger` címet. Minden végpont egy lenyitható sor; a **Try it out** gomb után kitölthetők a paraméterek és a törzs, az **Execute** elküldi a kérést, alatta látszik a státuszkód és a válasz.

### 1. teszt: a 427-es és 428-as évszám javítása (PUT)

A feladat szerint ennél a két rekordnál elírás van: helyesen 1974 az év (a fájlban 1975). PUT `/api/animals/427`, a törzs:

```json
{
  "id": 427,
  "name": "dunai ingola",
  "value": "100000",
  "year": 1974,
  "category": "körszájúak"
}
```

- A 428-ashoz ugyanígy: `"id": 428`, `"name": "tiszai ingola"`, `"value": "250000"`, `"year": 1974`, `"category": "körszájúak"`, az URL-ben is 428.
- A többi mezőt a GET `/api/animalsById/427` válaszából érdemes kimásolni, hogy csak az év változzon.
- Várt eredmény: 200 és a módosított objektum. Utána GET `/api/animalsByYear/1974` már tartalmazza a két ingolát.
- Ha a törzsben és az URL-ben eltér az ID, 400 a válasz („May not change the ID…”); ha nem létező ID, 404.
- Swaggerben a mintatörzs (*Example Value*) automatikusan kitöltődik a modell mezőivel, csak az értékeket kell átírni.

### 2. teszt: a 3 hiányzó gyűrűsféreg felvitele (POST)

POST `/api/animals`, ID nélkül (vagy `0`-val), mert azt a szerver adja:

```json
{
  "name": "Baradla-barlangi giliszta",
  "value": "100000",
  "year": 2022,
  "category": "gyűrűsférgek"
}
```

- A másik kettő: „magyar nadály”, érték 25000, év 2008; „orvosi pióca”, érték 25000, év 2008; mindkettő `gyűrűsférgek` kategória.
- **Fontos**: az értéket a CSV formátumában (csak számjegyek, pl. `"100000"`) add meg, ne „100 000 Ft” alakban! A konzol kliens `int.Parse`-szal dolgozza fel az értékeket, és a „Ft”-os szövegen kivételt dobna.
- Várt eredmény: 200 és az objektum az új ID-vel (ennél a fájlnál 1243, 1244, 1245, ha a legnagyobb meglévő ID 1242).
- Utána a GET `/api/categories` válaszában megjelenik a `gyűrűsférgek`, a GET `/api/animalsByCategory/gyűrűsférgek` pedig a 3 állatot adja.
- Az API újraindítása után a felvitt adatok eltűnnek (csak memóriában voltak), ezért a kliens tesztelése előtt ne indítsd újra.

### Ugyanez `.http` fájllal (VS / Rider beépített HTTP kliense)

A projektben van egy `.http` fájl; a kérések fölött megjelenő *Send request* / futtatás ikonnal küldhetők el. A sablonból maradt `weatherforecast` kérést írd át:

```http
@host = http://localhost:5135

PUT {{host}}/api/animals/428
Content-Type: application/json

{"id":428,"name":"tiszai ingola","value":"250000","year":1974,"category":"körszájúak"}

###
```

- A `@host` változó, a `{{host}}` helyére helyettesítődik; a kéréseket `###` sor választja el.
- A metódus + URL sor után jönnek a fejlécek, majd **egy üres sor**, és utána a törzs. Az üres sor kötelező.
- POST-nál és PUT-nál a `Content-Type: application/json` fejléc nélkül 415-ös hibát kapsz (nem támogatott formátum).
- Swagger és `.http` egyenértékű; a dolgozatban az használható, amelyik gyorsabb.
- Böngészőből (címsorba írva) csak GET kérés küldhető, a többihez ezek az eszközök kellenek.

### Várt eredmények ennél a CSV-nél (önellenőrzéshez)

- Legnagyobb eszmei érték: **1000000**, 14 állat tartozik hozzá.
- Kategóriák darabszáma (a POST-ok előtt): emlősök 59, halak 32, hüllők 15, ízeltlábúak 669, kétéltűek 18, körszájúak 2, madarak 402, puhatestűek 45. A POST-ok után: gyűrűsférgek 3.
- Összesen 1242 állat van a fájlban (a fejléc nélkül).
- Ha a dolgozatban más adatfájl van, ezek a számok természetesen mások lesznek, de a módszer ugyanaz.

---

## 11. Konzol kliens: `ApiHandler` osztály

A konzol projektben egy külön osztály végzi a HTTP kommunikációt, a `Program.cs` csak meghívja és kiírja az eredményt. A `HttpClient` egyetlen példányát az osztály mezőjében tartjuk (nem hozunk létre kérésenként újat).

```csharp
public class ApiHandler
{
    private readonly HttpClient _httpClient;

    public ApiHandler(string baseUrl)
    {
        _httpClient = new HttpClient { BaseAddress = new Uri(baseUrl) };
        _httpClient.DefaultRequestHeaders.Accept.Add(
            new MediaTypeWithQualityHeaderValue("application/json"));
    }
```

- Kell hozzá: `using System.Net.Http.Headers;` (a `MediaTypeWithQualityHeaderValue` miatt) és `using System.Text.Json;` (a JSON visszaalakításhoz).
- A `BaseAddress` az alapcím; a kérésekben már csak a végpont relatív nevét kell megadni.
- **Perjel-szabály**: az alapcím végén legyen `/` (`http://localhost:5135/api/`), a relatív útvonal elején pedig **ne** legyen (`animals`). Ha bármelyik eltér, az `api/` rész kieshet az URL-ből, és 404-et kapsz.
- Az `Accept` fejléc jelzi a szervernek, hogy JSON választ várunk; az API enélkül is JSON-t adna, de így szabályos.
- Az eredeti megoldás előbb `Accept.Clear()`-t is hív; új klienstnél az üres, így elhagyható.

### A válasz típusa: `AnimalResponse` record

A kliens nem látja az API projekt `Animal` osztályát (külön program), ezért saját típust kell definiálni a JSON fogadására. Az eredeti megoldás egy egysoros `record`-ot használ az `ApiHandler`-en belül:

```csharp
public record AnimalResponse(int id, string name, string value, int year, string category);
```

- A `record` egy sorban létrehoz egy osztályt konstruktorral és csak olvasható tulajdonságokkal (ez az ún. pozicionális record).
- **A kisbetűs nevek trükkje**: a `JsonSerializer.Deserialize` alapból kis- és nagybetű-érzékeny, az API pedig camelCase neveket küld (`name`). A kisbetűs tulajdonságnevek így pontosan egyeznek a JSON-nal.
- Ha nagybetűs (`Name`) neveket használnál, a mezők üresek maradnának! Ilyenkor beállítás kell: `new JsonSerializerOptions(JsonSerializerDefaults.Web)` vagy `PropertyNameCaseInsensitive = true`, és ezt át kell adni a `Deserialize`-nak.
- Mivel a record az `ApiHandler`-en belül van, kívülről `ApiHandler.AnimalResponse` a neve (a `Program.cs`-ben így hivatkozunk rá).
- Pozicionális recordnál is a konstruktor paraméterneveinek kell egyezniük a JSON mezőkkel, ugyanúgy, mint az API `Animal` osztályánál.

### Általános lista-lekérdező segédmetódus

Három végpont is állatlistát ad vissza, ezért egy privát segédmetódus végzi a közös munkát: kérés, státusz ellenőrzés, szöveg kiolvasása, visszaalakítás.

```csharp
private async Task<List<AnimalResponse>?> GetAnimals(string path)
{
    HttpResponseMessage response = await _httpClient.GetAsync(path);
    if (!response.IsSuccessStatusCode)
        return null;

    string content = await response.Content.ReadAsStringAsync();
    List<AnimalResponse> animals = JsonSerializer.Deserialize<List<AnimalResponse>>(content) ?? [];
    return animals.Count == 0 ? null : animals;
}
```

- `async` / `await`: a hálózati kérés ideje alatt a szál nem blokkolódik; az `await` megvárja az eredményt, és utána folytatja. Aszinkron metódus visszatérési típusa `Task<T>`.
- Az `IsSuccessStatusCode` 200–299 között igaz. A 404-et (pl. nincs állat abban az évben) így `null`-ként adjuk tovább, a hívó ebből tudja, mit írjon ki.
- A `??` operátor: ha a bal oldal `null`, a jobb oldalt használja; a `[]` üres lista (collection expression, C# 12-től).
- A `null` jelentése tehát mindig: „nincs eredmény vagy hiba történt”. A hívónak ezt ellenőriznie kell, különben `NullReferenceException` jön.
- Ha az API nem fut, a `GetAsync` `HttpRequestException`-t dob (kapcsolat elutasítva); ezt a dolgozatban elég, ha tudod értelmezni.

### A szűrő végpontok hívása

Ezek a metódusok csak összerakják a relatív útvonalat, és a segédmetódusra bízzák a többit. A kategória nevét URL-kódoljuk, mert ékezetes lehet.

```csharp
public Task<List<AnimalResponse>?> AnimalsProtectedInYear(int year)
    => GetAnimals($"animalsByYear/{year}");

public Task<List<AnimalResponse>?> AnimalsByCategory(string category)
    => GetAnimals($"animalsByCategory/{Uri.EscapeDataString(category)}");
```

- A `$"..."` interpolált szöveg: a `{}` közé írt kifejezés értéke kerül a szövegbe.
- Az `Uri.EscapeDataString` az ékezeteket és szóközöket `%xx` alakra kódolja. Az eredeti megoldás e nélkül adja át, ami a `HttpClient` automatikus kódolása miatt az itteni kategóriákkal szintén működik, de a kódolás a biztos.
- Az eredeti megoldás `async`/`await`-tel írja ugyanezt (`return await GetAnimals(...)`); a különbség csak formai, a működés azonos.
- A hívó oldalon mindkét forma ugyanúgy `await`-elhető.
- A következő két metódus (legnagyobb érték, ID szerinti lekérdezés) már tartalmaz saját logikát is.

### 3/a – a legnagyobb eszmei értékű állatok

Nincs rá külön végpont, ezért az összes állatot lekérjük, és a kliens számol: előbb meghatározza a legnagyobb értéket, majd kiválogatja az ezzel egyező állatokat (több is lehet!).

```csharp
public async Task<List<AnimalResponse>?> HighestValuedAnimals()
{
    List<AnimalResponse>? animals = await GetAnimals("animals");
    if (animals == null) return null;

    int highestValue = animals.Max(x => int.Parse(x.value));
    return animals.Where(x => int.Parse(x.value) == highestValue).ToList();
}
```

- Az érték szövegként jön, ezért `int.Parse`-szal alakítjuk számmá. Szövegként összehasonlítva rossz lenne a sorrend („90000” > „1000000” betűrend szerint).
- A `Max` a legnagyobb számot adja vissza, a `Where` + `ToList` a vele egyezőket listává gyűjti.
- Ha az értékek között „Ft”-os vagy szóközös szöveg is lehet, robusztusabb a számjegyek kiszűrése: `int.Parse(new string(x.value.Where(char.IsDigit).ToArray()))`.
- Az eredeti megoldás nem a segédmetódust hívja, hanem ugyanazt a kérés–ellenőrzés–visszaalakítás sort írja le még egyszer; a végeredmény azonos.
- Ennél a fájlnál a válasz 14 állat 1000000 értékkel.

### 3/b – állat ID alapján

Itt egyetlen objektum jön vissza (nem lista), ezért a visszaalakítás típusa `AnimalResponse`. Nem létező ID esetén az API 404-et ad, ezt `null`-lá alakítjuk.

```csharp
public async Task<AnimalResponse?> AnimalById(int id)
{
    HttpResponseMessage response = await _httpClient.GetAsync($"animalsById/{id}");
    if (!response.IsSuccessStatusCode)
        return null;

    string content = await response.Content.ReadAsStringAsync();
    return JsonSerializer.Deserialize<AnimalResponse>(content);
}
```

- A visszatérési típus `AnimalResponse?`, a kérdőjel jelzi, hogy lehet `null`.
- Az eredeti megoldás a végén `!` operátort használ (`Deserialize<...>(content)!`): ez csak a fordító figyelmeztetését némítja el, futásidőben nem ellenőriz semmit.
- Az ellenőrzés sorrendje mindig: előbb státuszkód, utána tartalom. Hibás válasznál a törzs nem állat, hanem hibaszöveg, amit nem lehet `AnimalResponse`-zá alakítani.
- Ugyanez a minta a kategórialistánál is, csak ott `List<string>` a cél típus.
- A WPF részben ugyanezt a metódust használjuk a szerkesztendő állat betöltésére.

### 3/d–e – a kategóriák lekérése

```csharp
public async Task<List<string>?> GetCategories()
{
    HttpResponseMessage response = await _httpClient.GetAsync("categories");
    if (!response.IsSuccessStatusCode)
        return null;

    string content = await response.Content.ReadAsStringAsync();
    List<string> categories = JsonSerializer.Deserialize<List<string>>(content) ?? [];
    return categories.Count == 0 ? null : categories;
}
```

- A végpont szövegek tömbjét adja, ezért a cél típus `List<string>`.
- A sorrend már az API-ból ábécérendben jön, a kliensnek nem kell rendeznie.
- Ez az `ApiHandler` utolsó metódusa; az osztály záró kapcsos zárójelét ne felejtsd el.
- Az osztály így összesen 6 publikus metódust kínál, egyet-egyet minden konzolos részfeladathoz (a 3/e kettőt is használ).
- A következő rész röviden bemutat egy egyszerűbb, beépített alternatívát a visszaalakításra.

### Egyszerűbb alternatíva: `GetFromJsonAsync`

A `System.Net.Http.Json` névtér bővítő metódusai egy lépésben küldik a kérést és alakítják vissza a JSON-t, ráadásul a „web” alapbeállításokkal (kis- és nagybetű-érzéketlenül), így nagybetűs tulajdonságnevekkel is működnek.

```csharp
List<AnimalResponse>? all = await _httpClient.GetFromJsonAsync<List<AnimalResponse>>("animals");
```

- Kell hozzá: `using System.Net.Http.Json;` (külön csomag nem kell, a .NET része).
- **Hátránya**: ha a válasz nem sikeres (pl. 404), nem `null`-t ad, hanem `HttpRequestException`-t dob. Ezért a 404-et adó végpontoknál `try`/`catch` kell köré, vagy maradj a fenti, státuszkódot ellenőrző mintánál.
- Párjai: `PostAsJsonAsync`, `PutAsJsonAsync` (küldés), és a válaszon `Content.ReadFromJsonAsync<T>()` (fogadás). A WPF részben ezeket használjuk.
- A feladat megoldásához bármelyik út elfogadható; a lényeg, hogy az adat az API-ból jöjjön.
- Ha bizonytalan vagy, maradj az eredeti mintánál: az minden esetet kezel, és könnyű fejből leírni.

---

## 12. Konzol kliens: `Program.cs` – a 3/a–3/e feladatok

A `Main` metódusnak aszinkronnak kell lennie, mert `await`-tel hívjuk az `ApiHandler` metódusait. Top-level statements esetén ez automatikus, ott közvetlenül írható az `await`.

```csharp
static async Task Main(string[] args)
{
    Console.OutputEncoding = System.Text.Encoding.UTF8;
    ApiHandler apiHandler = new ApiHandler("http://localhost:5135/api/");
```

- Az `async Task Main` a C# 7.1 óta megengedett belépési pont.
- Az `OutputEncoding` beállítása Windows konzolon kell ahhoz, hogy az ő és ű betűk helyesen jelenjenek meg (az eredeti megoldásban nincs benne; ha kérdőjelek jelennek meg, ez a megoldás).
- Az alapcímbe a `launchSettings.json`-ban látott portot írd, és ne hagyd le a végéről az `api/`-t és a perjelet.
- Az `ApiHandler` példányt egyszer hozzuk létre, és minden feladatnál ugyanazt használjuk.
- A részfeladatokat egymás után, sorszámozott fejléccel írjuk ki („1. feladat:” stb.), behúzással (`\t`) az olvashatóság miatt.

### 3/a – legnagyobb érték és a hozzá tartozó állatok

```csharp
List<ApiHandler.AnimalResponse>? highest = await apiHandler.HighestValuedAnimals();
Console.WriteLine("1. feladat:");
if (highest == null)
    Console.WriteLine("\tA keresett állatok nincsenek eltárolva.");
else
{
    Console.WriteLine($"\tA legnagyobb eszmei érték: {highest[0].value}");
    foreach (ApiHandler.AnimalResponse a in highest)
        Console.WriteLine($"\t{a.id} - {a.name} - {a.year} - {a.category}");
}
```

- Az érték a lista bármelyik eleméből kiolvasható, hiszen mindegyiknek ugyanaz; ezért elég a `highest[0]`.
- A `null` ellenőrzés kötelező, mert hiba esetén a segédmetódus `null`-t ad.
- A kiírás formája szabadon választható, de minden kért adat legyen benne (érték + az állatok).
- Ha a forma számít, a kiírás bővíthető pl. „Ft” utótaggal: `{highest[0].value} Ft`.
- A `foreach` ciklusváltozó típusát `var`-ral is írhatod, ha rövidebb.

### 3/b – ID beolvasása és az állat adatai

```csharp
Console.Write("\tAdd meg egy állat azonosítóját: ");
int inputId = int.Parse(Console.ReadLine()!);
ApiHandler.AnimalResponse? animal = await apiHandler.AnimalById(inputId);

Console.WriteLine(animal == null
    ? "\tNincs állat ilyen azonosítóval."
    : $"\t{animal.id} - {animal.name} - {animal.value} - {animal.year} - {animal.category}");
```

- A feladat az **összes** adatot kéri, ezért az érték (`value`) is szerepeljen a kiírásban (az eredeti megoldás kiírásából ez kimaradt).
- A `Console.ReadLine()` `string?`-et ad; a `!` a nullable figyelmeztetést némítja.
- Hibás bemenetnél (betű) az `int.Parse` kivételt dob. Biztosabb az `int.TryParse(Console.ReadLine(), out int inputId)`, és hamis eredménynél hibaüzenet vagy újrakérés.
- A `? :` feltételes operátor itt két különböző szöveg közül választ, így egyetlen `WriteLine` elég.
- A 3/c ugyanígy épül fel, csak évet kér be és listát kap vissza.

### 3/c – év beolvasása és az abban az évben védetté nyilvánított állatok

```csharp
Console.Write("\tAdd meg a védetté nyilvánítás évét: ");
int inputYear = int.Parse(Console.ReadLine()!);
List<ApiHandler.AnimalResponse>? byYear = await apiHandler.AnimalsProtectedInYear(inputYear);

if (byYear == null)
    Console.WriteLine("\tEgy állat sem lett védetté nyilvánítva ebben az évben.");
else
    foreach (ApiHandler.AnimalResponse a in byYear)
        Console.WriteLine($"\t{a.id} - {a.name} - {a.category}");
```

- Az API üres eredménynél 404-et ad, amit az `ApiHandler` `null`-ra fordít, így a „nincs ilyen” ág is működik.
- Az eredeti megoldás a változót `inputYearId`-nek nevezi; a név mindegy, de a beszédes név segít.
- Jó tesztértékek: 1974 (sok találat, köztük a javított ingolák), és egy biztosan üres év, pl. 1800.
- Ha a feladat csak a neveket kéri, elég az `a.name` kiírása; a több adat nem hiba.
- A feladat eddig egy-egy kérést igényelt; a 3/e már kérések sorozatát.

### 3/d – kategóriák vesszővel elválasztva

```csharp
List<string>? categories = await apiHandler.GetCategories();
Console.WriteLine(categories == null
    ? "\tNem sikerült lekérni a kategóriákat."
    : $"\tAz összes kategória: {string.Join(", ", categories)}");
```

- A `string.Join(elválasztó, lista)` egy szöveggé fűzi az elemeket a megadott elválasztóval.
- **Figyelem**: a feladat **vesszőt** kér. Az eredeti megoldásban itt pontosvessző (`';'`) szerepel, ami eltér a feladattól – a dolgozatban `", "` legyen.
- A kategóriák listáját egy változóban megtartjuk, mert a 3/e is ugyanezt használja (nem kell újra lekérni).
- A sorrend az API-ból már ábécérendű.
- A változót a 3/e előtt nem szabad felülírni.

### 3/e – hány állat van az egyes kategóriákban

Két lehetséges megoldás van. Az eredeti megoldás kategóriánként meghívja a `animalsByCategory` végpontot, és megszámolja a visszakapott listát:

```csharp
if (categories != null)
{
    foreach (string category in categories)
    {
        List<ApiHandler.AnimalResponse>? list = await apiHandler.AnimalsByCategory(category);
        Console.WriteLine($"\t{category}: {list?.Count ?? 0}");
    }
}
```

- A `?.` (null-feltételes) operátor: ha a lista `null`, nem dob hibát, hanem `null`-t ad, amit a `?? 0` nullára cserél.
- Ez a megoldás annyi kérést küld, ahány kategória van (itt 8–9) – kis adatnál ez rendben van, és mutatja a végpont használatát.
- **Másik megoldás** egyetlen kéréssel: lekérjük az összes állatot, és a kliens csoportosít: `all.GroupBy(x => x.category)`, majd minden csoportra `g.Key` és `g.Count()`.
- A `GroupBy` utáni sorrend a csoportok első előfordulási sorrendje; ábécérendhez `.OrderBy(g => g.Key)` kell.
- Ha a `categories` `null`, érdemes egy hibaüzenetet is kiírni egy `else` ágban, ahogy az eredeti megoldás teszi.

---

## 13. Futtatás: az API és a kliens együtt

A konzol kliens csak akkor kap adatot, ha közben az API is fut. Három lehetőség:

- **Visual Studio**: a solutionre jobb klikk → *Configure Startup Projects* → *Multiple startup projects* → mindkettőnél *Start*, az API legyen elöl. Ezután az F5 mindkettőt elindítja.
- **Rider**: futtatási konfigurációk → *Edit Configurations* → `+` → *Compound*, és bele mindkét projekt konfigurációja. Vagy egyszerűen: előbb indítsd az API-t, utána külön a konzolt.
- **Parancssor**: két külön terminál, az elsőben az API, a másodikban a kliens:

```bash
dotnet run --project VedettAllatok_VB_API --launch-profile http
dotnet run --project VedettAllatok_VB_Console
```

- Az első parancs addig fut, amíg le nem állítod (Ctrl+C), ezért kell a második terminál.
- A `--launch-profile http` a `launchSettings.json` `http` profilját használja, így biztosan az 5135-ös porton indul.
- Az API indulását a konzolban a „Now listening on: http://localhost:5135” sor jelzi; a klienst csak ezután érdemes indítani.
- Ha egyszerre indítod a kettőt, előfordulhat, hogy a kliens gyorsabb és még nem éri el az API-t; ilyenkor futtasd újra a klienst.
- A POST/PUT tesztek eredménye csak addig látszik a kliensben, amíg az API ugyanaz a futó példánya.

---

## 14. Gyakori hibák és megoldásuk

- **404 minden kérésre**: hiányzik a `MapControllers()`, vagy elírt útvonal, vagy az `ApiHandler` alapcíme / perjele rossz (lásd perjel-szabály).
- **„Connection refused” / `HttpRequestException` a kliensben**: nem fut az API, vagy más porton fut, mint amit a kliens használ.
- **Üres mezők a kliensben (0 és null értékek)**: a record tulajdonságnevei nem egyeznek a JSON nevekkel (nagybetűs nevek a beállítás nélkül).
- **`FormatException` a 3/a-nál**: valamelyik érték nem csak számjegy (pl. „Ft”-os szöveggel vittél fel adatot). Javítsd PUT-tal, vagy használd a számjegy-szűrős átalakítást.
- **`FileNotFoundException` az API indulásakor**: a CSV nem másolódik a kimenetbe, vagy rossz az útvonal.
- **A POST-olt adat eltűnik**: az API újraindult, vagy a tároló nem singletonként van regisztrálva.
- **415 Unsupported Media Type**: POST/PUT kérésnél hiányzik a `Content-Type: application/json` fejléc.
- **400 a PUT-nál**: a törzsben lévő `id` nem egyezik az URL-belivel, vagy hiányzik egy kötelező mező.
- **Ékezetek helyett kérdőjelek a konzolban**: `Console.OutputEncoding = Encoding.UTF8`.
- **A Swagger oldal nem létezik**: nincs telepítve a SwaggerUI csomag, nem fejlesztői módban fut, vagy rossz a `SwaggerEndpoint` címe (`/openapi/v1.json`).

### LINQ puska (a megoldásban használt metódusok)

| Metódus | Mit csinál | Hol használtuk |
|---|---|---|
| Where | szűr feltétel alapján | év, kategória, legnagyobb érték |
| Select | minden elemből kivesz/átalakít valamit | kategóriák |
| Distinct | ismétlődések kiszűrése | kategóriák |
| OrderBy | növekvő rendezés (OrderByDescending: csökkenő) | kategóriák, WPF névsor |
| FirstOrDefault | első egyező elem vagy null | ID szerinti keresés |
| Any | van-e legalább egy elem | üres eredmény vizsgálata |
| Max | legnagyobb érték | új ID, legnagyobb eszmei érték |
| Count | elemszám | 3/e |
| GroupBy | csoportosítás kulcs szerint | 3/e alternatív megoldás |
| ToList | listává alakítás (azonnali kiértékelés) | eredmények átadása |
| Skip | az első n elem kihagyása | CSV fejléc |

### Controller válasz-segédek puskája

| Metódus | Státusz | Mikor |
|---|---|---|
| Ok(adat) | 200 | sikeres lekérdezés / módosítás |
| CreatedAtAction(...) | 201 | sikeres létrehozás (opcionális, szebb REST) |
| NoContent() | 204 | sikeres törlés |
| BadRequest(üzenet) | 400 | hibás kérés (pl. eltérő ID) |
| NotFound(üzenet) | 404 | nincs ilyen elem / üres eredmény |

---

## Függelék: WPF kliens (4. feladat)

> Ez a rész az eredeti megoldásban még nincs elkészítve; az alapok és egy lehetséges megoldás vázlata, hogy dokumentáció nélkül is el lehessen indulni.

### W1. Mi a WPF röviden

- A WPF (Windows Presentation Foundation) Windowsos asztali grafikus alkalmazások készítésére való keretrendszer. **Csak Windowson** fut és fordítható.
- Egy ablak két fájlból áll: a **XAML** (`MainWindow.xaml`) írja le a felületet (mi hol van), a **code-behind** (`MainWindow.xaml.cs`) a C# kódot (mi történik kattintásra).
- A vezérlőkre a XAML-ben adott `x:Name` névvel lehet hivatkozni a C# kódból, mintha mezők lennének.
- Eseményvezérelt: a XAML-ben megadjuk, melyik eseményre (pl. `Click`, `SelectionChanged`) melyik C# metódus fusson.
- A leggyakoribb vezérlők: `TextBox` (szövegbevitel), `TextBlock` / `Label` (kiírás, felirat), `Button` (gomb), `ListBox` (lista), `TabControl` + `TabItem` (fülek).
- Elrendezők: `Grid` (sorok/oszlopok rácsa), `StackPanel` (elemek egymás alatt vagy mellett), `Margin` (külső térköz, pl. `"10"` vagy `"0,5"`).

### W2. Projekt létrehozása

- **Visual Studio**: solutionre jobb klikk → *Add* → *New Project* → „WPF Application” (a .NET-es, nem a „.NET Framework”-ös!), neve pl. `VedettAllatok_VB_WPF`.
- **Rider**: *Add* → *New Project* → *Desktop Application* → WPF típus.
- **Parancssor**: `dotnet new wpf -n VedettAllatok_VB_WPF`, majd `dotnet sln add` a `.csproj`-ra.
- A sablon létrehozza az `App.xaml`-t (alkalmazás, indító ablak megadása) és a `MainWindow.xaml` + `.xaml.cs` párost; nekünk csak a `MainWindow` két fájlját kell szerkeszteni.
- A `.csproj`-ban a cél keretrendszer Windows-specifikus, és be van kapcsolva a WPF:

```xml
<PropertyGroup>
  <OutputType>WinExe</OutputType>
  <TargetFramework>net11.0-windows</TargetFramework>
  <UseWPF>true</UseWPF>
  <Nullable>enable</Nullable>
  <ImplicitUsings>enable</ImplicitUsings>
</PropertyGroup>
```

- A `-windows` végződés és a `UseWPF` nélkül a WPF osztályok nem érhetők el.
- A `WinExe` kimenet miatt nem nyílik mellé konzolablak.
- Ezt a sablon magától így állítja be, kézzel nem kell módosítani.
- A WPF kliensnek, mint a konzolnak, nem kell külön NuGet csomag.
- Futtatáskor itt is kell, hogy az API közben fusson (többprojektes indítás: lásd 13. fejezet, a konzol helyett a WPF projekttel).

### W3. Az `ApiHandler` újrahasznosítása + POST és PUT

A legegyszerűbb, ha a konzol projekt `ApiHandler.cs` fájlját átmásolod a WPF projektbe, és átírod a névterét (`namespace VedettAllatok_VB_WPF;`). A meglévő lekérdezések maradnak; két új metódus kell a mentéshez (PUT) és az új felvitelhez (POST). Ehhez kell: `using System.Net.Http.Json;`.

```csharp
public async Task<AnimalResponse?> PostAnimal(AnimalResponse animal)
{
    HttpResponseMessage response = await _httpClient.PostAsJsonAsync("animals", animal);
    if (!response.IsSuccessStatusCode) return null;
    return await response.Content.ReadFromJsonAsync<AnimalResponse>();
}
```

- A `PostAsJsonAsync` JSON-ná alakítja a recordot, és elküldi a törzsben; a `Content-Type` fejlécet is beállítja.
- A küldött `id` mindegy (pl. 0), a szerver felülírja; a válaszból olvassuk ki a kapott új azonosítót.
- A `ReadFromJsonAsync` a válasz törzsét alakítja vissza, kis- és nagybetű-érzéketlenül.
- A kisbetűs recordnevek JSON-ban is kisbetűsek maradnak, ami pont egyezik az API elvárásával.
- Hibánál (pl. 400) `null`-t adunk, a felület ebből írja ki, hogy nem sikerült.

```csharp
public async Task<bool> PutAnimal(AnimalResponse animal)
{
    HttpResponseMessage response = await _httpClient.PutAsJsonAsync($"animals/{animal.id}", animal);
    return response.IsSuccessStatusCode;
}
```

- A PUT-nál az URL-be és a törzsbe is ugyanaz az ID kerül, mert az API ellenőrzi az egyezést.
- Itt elég egy `bool`, mert a felületnek csak azt kell tudnia, sikerült-e a mentés.
- Mivel a record csak olvasható, mentéskor a beviteli mezőkből **új** recordot hozunk létre (lásd W6).
- A két új metódus a meglévők mellé kerül, ugyanabba az osztályba.
- A WPF ablak egyetlen `ApiHandler` példányt használ, mezőként tárolva.

### W4. A felület terve

A három részfeladatot három fülre (`TabItem`) osztjuk, így mindegyik felülete egyszerű marad, és nem zavarják egymást.

![WPF ablak terve](img/wpf_terv.png)

- **a) fül**: bal oldali lista a kategóriákkal; kattintásra a középső lista betölti az adott kategória állatainak nevét ábécérendben; arra kattintva jobb oldalt megjelenik az állat minden adata.
- **b) fül**: ID mező + „Betöltés” gomb; betöltés után 4 szerkeszthető mező (név, érték, év, kategória) + „Mentés” gomb (PUT).
- **c) fül**: 4 üres mező + „Felvitel” gomb (POST). ID mező nincs, mert a feladat szerint nem kérhetjük be.
- Az ablak `Loaded` eseményében töltjük be a kategóriákat, mert konstruktorban nem lehet `await`-et használni.
- Minden hálózati hívás aszinkron, így a felület nem fagy le a kérések alatt.

### W5. XAML – az ablak váza

A sablonban kapott `MainWindow.xaml` gyökéreleme a `Window`; a névtér-deklarációkat (`xmlns` sorok) hagyd úgy, ahogy a sablon létrehozta. A `Grid` tartalmát cseréld le egy `TabControl`-ra:

```xml
<Window x:Class="VedettAllatok_VB_WPF.MainWindow"
        Title="Védett állatok" Height="500" Width="900" Loaded="Window_Loaded">
    <!-- az xmlns sorok maradnak, ahogy a sablon létrehozta -->
    <TabControl Margin="5">
        <TabItem Header="a) Böngészés"> <!-- W5/a tartalom --> </TabItem>
        <TabItem Header="b) Szerkesztés"> <!-- W5/b tartalom --> </TabItem>
        <TabItem Header="c) Új állat"> <!-- W5/c tartalom --> </TabItem>
    </TabControl>
</Window>
```

- A `Loaded="Window_Loaded"` azt jelenti: az ablak betöltésekor fusson a code-behind `Window_Loaded` metódusa.
- Ha a XAML-ben eseménynevet írsz be, a VS felajánlja a kezelő metódus létrehozását (*New Event Handler*); a Rider hasonlóan (Alt+Enter). Így nem kell a paraméterlistát fejből tudni.
- Egy `TabItem`-nek egyetlen tartalma lehet, ezért abba mindig egy elrendezőt (`Grid` vagy `StackPanel`) teszünk.
- A `Header` a fül felirata.
- A `<!-- -->` XAML megjegyzés, a helyükre kerülnek a következő részletek.

### W5/a – a böngésző fül tartalma

Három egyforma szélességű oszlop: kategóriák, állatnevek, részletek.

```xml
<Grid Margin="10">
    <Grid.ColumnDefinitions>
        <ColumnDefinition/> <ColumnDefinition/> <ColumnDefinition/>
    </Grid.ColumnDefinitions>
    <ListBox x:Name="lstCategories" Grid.Column="0" Margin="5"
             SelectionChanged="lstCategories_SelectionChanged"/>
    <ListBox x:Name="lstAnimals" Grid.Column="1" Margin="5" DisplayMemberPath="name"
             SelectionChanged="lstAnimals_SelectionChanged"/>
    <TextBlock x:Name="txtDetails" Grid.Column="2" Margin="5" TextWrapping="Wrap"/>
</Grid>
```

- A `ColumnDefinition` szélesség nélkül egyenlő arányban osztja el a helyet; az elemet a `Grid.Column` (0-tól számozva) teszi a megfelelő oszlopba.
- A `ListBox` tartalmát kódból, az `ItemsSource` tulajdonsággal adjuk meg (egy listát kap).
- A `DisplayMemberPath="name"` megmondja, hogy az `AnimalResponse` objektumokból a `name` tulajdonság jelenjen meg; nélküle a record teljes szöveges alakja látszana.
- A kiválasztott elem a `SelectedItem` tulajdonságban van, maga az objektum (nem csak a neve), így a részletekhez nem kell újabb kérés.
- A `SelectionChanged` esemény minden kiválasztás-változáskor lefut, akkor is, ha a lista tartalma lecserélődik (ilyenkor a kiválasztott elem `null` lehet – ezt kezelni kell).

### W5/b – a szerkesztés fül tartalma

```xml
<StackPanel Margin="10" Width="300" HorizontalAlignment="Left">
    <Label Content="Azonosító:"/> <TextBox x:Name="txtEditId"/>
    <Button Content="Betöltés" Margin="0,5" Click="btnLoad_Click"/>
    <Label Content="Név:"/>       <TextBox x:Name="txtEditName"/>
    <Label Content="Érték:"/>     <TextBox x:Name="txtEditValue"/>
    <Label Content="Év:"/>        <TextBox x:Name="txtEditYear"/>
    <Label Content="Kategória:"/> <TextBox x:Name="txtEditCategory"/>
    <Button Content="Mentés" Margin="0,10" Click="btnSave_Click"/>
</StackPanel>
```

- A `StackPanel` alapból egymás alá rakja az elemeit, így a felirat–mező párok sorban követik egymást.
- A `Label` csak felirat; a `TextBox` szerkeszthető mező, a tartalma a `Text` tulajdonságban van (mindig szöveg!).
- A gombok `Click` eseménye köti őket a code-behind metódusokhoz.
- A `Margin="0,5"` jelentése: bal-jobb 0, fent-lent 5 képpont térköz.
- A `Width` és a `HorizontalAlignment` csak a kinézetet szabja meg, a működésre nincs hatása; elhagyhatók.

### W5/c – az új állat fül tartalma

```xml
<StackPanel Margin="10" Width="300" HorizontalAlignment="Left">
    <Label Content="Név:"/>       <TextBox x:Name="txtNewName"/>
    <Label Content="Érték:"/>     <TextBox x:Name="txtNewValue"/>
    <Label Content="Év:"/>        <TextBox x:Name="txtNewYear"/>
    <Label Content="Kategória:"/> <TextBox x:Name="txtNewCategory"/>
    <Button Content="Felvitel" Margin="0,10" Click="btnAdd_Click"/>
</StackPanel>
```

- Ugyanaz a felépítés, mint a szerkesztésnél, de ID mező nincs, és a mezőnevek mások (`txtNew...`), mert egy ablakon belül minden `x:Name` egyedi kell, hogy legyen.
- A kategória lehetne lenyíló lista (`ComboBox`) is a meglévő kategóriákkal, de akkor új kategóriát (pl. gyűrűsférgek) nem lehetne felvinni – a szöveges mező egyszerűbb és rugalmasabb.
- Felvitel után érdemes a mezőket kiüríteni (`txtNewName.Text = "";` stb.).
- A XAML ezzel kész; a következő lépés a code-behind (`MainWindow.xaml.cs`).
- Ha a fordító azt írja, hogy egy eseménykezelő nem létezik, a XAML-ben megadott név és a C# metódus neve nem egyezik.

### W6. Code-behind – mezők, konstruktor, betöltés

```csharp
public partial class MainWindow : Window
{
    private readonly ApiHandler _api = new("http://localhost:5135/api/");
    private int? _editedId;

    public MainWindow() => InitializeComponent();

    private async void Window_Loaded(object sender, RoutedEventArgs e)
        => lstCategories.ItemsSource = await _api.GetCategories();
```

- A `partial` azért kell, mert az osztály másik felét a XAML-ből a fordító generálja (abban vannak a `x:Name`-es mezők).
- Az `InitializeComponent()` építi fel a XAML-ben leírt felületet; ezt a sablon már beírta a konstruktorba, maradjon ott.
- Az eseménykezelők **`async void`** típusúak: ez az egyetlen hely, ahol az `async void` helyes, mert az esemény-aláírás `void`-ot vár.
- Az `_editedId` tárolja, melyik állatot töltöttük be szerkesztésre; a `int?` miatt lehet `null` (még nincs betöltve semmi).
- Ha az API nem fut, itt `HttpRequestException` keletkezik és leáll a program; egy `try`/`catch` + `MessageBox.Show(...)` köré tehető, hogy érthető hibaüzenet jelenjen meg.

### W6/a – kategória és állat kiválasztása

```csharp
private async void lstCategories_SelectionChanged(object sender, SelectionChangedEventArgs e)
{
    if (lstCategories.SelectedItem is not string category) return;

    List<ApiHandler.AnimalResponse>? animals = await _api.AnimalsByCategory(category);
    lstAnimals.ItemsSource = animals?.OrderBy(x => x.name).ToList();
    txtDetails.Text = "";
}
```

- Az `is not string category` minta egyszerre ellenőriz és típust vált: ha nincs kiválasztva semmi (`null`), azonnal kilépünk, különben a `category` változóban a kiválasztott szöveg van.
- A feladat ábécérendet kér, ezért az `OrderBy(x => x.name)` itt a kliensben rendez (az API nem rendezi az állatokat).
- Az `ItemsSource` új listára cserélése a középső listát teljesen újratölti, és a kiválasztás is törlődik.
- A részletek mezőt kiürítjük, hogy ne maradjon ott egy másik kategória állatának adata.
- A kódhoz kell `using System.Windows.Controls;` a `SelectionChangedEventArgs` miatt (a sablon általában már tartalmazza).

```csharp
private void lstAnimals_SelectionChanged(object sender, SelectionChangedEventArgs e)
{
    if (lstAnimals.SelectedItem is not ApiHandler.AnimalResponse a) return;

    txtDetails.Text = $"Azonosító: {a.id}\nNév: {a.name}\nÉrték: {a.value}\n" +
                      $"Év: {a.year}\nKategória: {a.category}";
}
```

- Ez a kezelő nem `async`, mert nem küld kérést: a kiválasztott objektumban már minden adat benne van.
- A `\n` sortörés a `TextBlock`-ban új sort kezd; a `TextWrapping="Wrap"` a hosszú sorokat tördeli.
- Új kategória választásakor a középső lista kiválasztása megszűnik, ilyenkor az `is not` ág miatt nem történik semmi.
- Ezzel a 4/a kész: kategória → névsor → minden adat.
- A következő két kezelő a b) fül két gombjához tartozik.

### W6/b – betöltés ID alapján és mentés

```csharp
private async void btnLoad_Click(object sender, RoutedEventArgs e)
{
    if (!int.TryParse(txtEditId.Text, out int id)) { MessageBox.Show("Hibás azonosító!"); return; }
    ApiHandler.AnimalResponse? a = await _api.AnimalById(id);
    if (a == null) { MessageBox.Show("Nincs ilyen azonosítójú állat."); return; }

    _editedId = a.id;
    txtEditName.Text = a.name;              txtEditValue.Text = a.value;
    txtEditYear.Text = a.year.ToString();   txtEditCategory.Text = a.category;
}
```

- Az `int.TryParse` nem dob kivételt hibás bemenetre, hanem `false`-t ad; így a felhasználó üzenetet kap a program leállása helyett.
- A `MessageBox.Show(...)` egy felugró ablakban mutatja az üzenetet.
- A `TextBox.Text` mindig szöveg, ezért az évet `ToString()`-gel kell beírni, visszafelé pedig számmá alakítani.
- Az `_editedId` megjegyzi a betöltött ID-t; mentéskor ezt használjuk, így ha közben valaki átírja az ID mezőt, nem rossz állat íródik felül.
- Egy sorba két utasítás is írható pontosvesszővel elválasztva; ez csak tömörítés, külön sorban is ugyanaz.

```csharp
private async void btnSave_Click(object sender, RoutedEventArgs e)
{
    if (_editedId == null || !int.TryParse(txtEditYear.Text, out int year))
    { MessageBox.Show("Előbb tölts be egy állatot, és az év legyen szám!"); return; }

    var animal = new ApiHandler.AnimalResponse(_editedId.Value, txtEditName.Text,
        txtEditValue.Text, year, txtEditCategory.Text);
    bool ok = await _api.PutAnimal(animal);
    MessageBox.Show(ok ? "Sikeres mentés." : "A mentés nem sikerült.");
}
```

- A mezők aktuális tartalmából új recordot készítünk, és PUT-tal elküldjük.
- Az `_editedId.Value` a nullázható `int?` tényleges értéke; csak akkor szabad lekérni, ha nem `null` (ezt fent ellenőriztük).
- Mentés után a változás az a) fülön is látszik, ha ott újra kiválasztod a kategóriát (új kérés megy ki).
- Ha a kategóriát is átírtad, az állat a másik kategória listájában jelenik meg.
- Kipróbálásra jó: a 427-es ID betöltése, az év átírása 1974-re, mentés (ez épp a feladat javítása).

### W6/c – új állat felvitele

```csharp
private async void btnAdd_Click(object sender, RoutedEventArgs e)
{
    if (!int.TryParse(txtNewYear.Text, out int year)) { MessageBox.Show("Az év legyen szám!"); return; }

    var animal = new ApiHandler.AnimalResponse(0, txtNewName.Text, txtNewValue.Text,
        year, txtNewCategory.Text);
    ApiHandler.AnimalResponse? created = await _api.PostAnimal(animal);
    MessageBox.Show(created == null ? "A felvitel nem sikerült." : $"Felvéve, új azonosító: {created.id}");
}
```

- Az ID helyére 0 kerül, a szerver adja a valódit, amit a válaszból kiírunk.
- Sikeres felvitel után érdemes a kategórialistát frissíteni (`lstCategories.ItemsSource = await _api.GetCategories();`), hogy egy új kategória (pl. gyűrűsférgek) is megjelenjen az a) fülön.
- Üres név vagy kategória esetén érdemes kliensoldalon is ellenőrizni (`string.IsNullOrWhiteSpace`), mielőtt elküldjük.
- Az értéket itt is csak számjegyekkel add meg, hogy a konzol kliens legnagyobb-érték számítása ne hasaljon el.
- Kipróbálásra: a három gyűrűsféreg felvitele ezen a fülön.

### W7. WPF – gyakori hibák

- **Az ablak üres, a lista nem töltődik**: nem fut az API, vagy a `Loaded` esemény nincs bekötve a XAML-ben.
- **„The name 'lstAnimals' does not exist”**: elírt `x:Name`, vagy a XAML és a C# osztály névtere nem egyezik (`x:Class` értéke).
- **A lista elemei helyett hosszú szöveg látszik** (pl. `AnimalResponse { id = ... }`): hiányzik a `DisplayMemberPath`.
- **`NullReferenceException` kiválasztásnál**: a `SelectedItem` `null` volt (pl. lista újratöltésekor); az `is not` mintás ellenőrzés megoldja.
- **A program hálózati hibánál leáll**: `async void` kezelőben a kivétel az egész alkalmazást leállítja, ezért a kéréseket `try`/`catch (HttpRequestException)` blokkba érdemes tenni.
- **Nem fordul Linuxon/macOS-en**: a WPF csak Windowson működik.
