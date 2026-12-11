Albert Drobakha
TA-25B

## Avaliku API kasutamine

Arenduskeskkonnas loob `SeedData` sisselogimiseks kaks kasutajat:

| Kasutajanimi | Parool | Õigus |
| --- | --- | --- |
| `admin` | `Admin123!` | Admin |
| `user` | `User123!` | Tavakasutaja |

Esmalt tee `POST /api/Authentication/authenticate` kehaga `{"userName":"user","password":"User123!"}` ja kasuta saadud JWT-d järgnevates päringutes `Authorization: Bearer <token>` päises. Admini halduskontrollerid nõuavad Admin rolli. Avalik kasutaja API nõuab sisselogimist ning sisaldab:

| Meetod ja aadress | Tegevus |
| --- | --- |
| `GET /api/Public/my/portfolios` | Minu portfellide loetelu |
| `GET /api/Public/my/portfolios/{id}` | Minu portfelli ja varade vaatamine |
| `POST /api/Public/my/portfolios` | Portfelli loomine (`{"name":"Minu portfell"}`) |
| `PUT /api/Public/my/portfolios/{id}` | Minu portfelli nime muutmine (`{"name":"Uus nimi"}`) |
| `DELETE /api/Public/my/portfolios/{id}` | Minu portfelli kustutamine |
| `GET /api/Public/asset-classes` | Avalike varaklasside loetelu |
| `POST /api/Public/my/portfolios/{id}/assets` | Vara lisamine (`name`, `ticker`, `assetClassId`) |
| `PUT /api/Public/my/assets/{id}` | Minu vara muutmine (`name`, `ticker`, `assetClassId`) |
| `DELETE /api/Public/my/assets/{id}` | Minu vara eemaldamine |
| `GET /api/Public/my/monthly-history` | Minu kuuväärtuste ajalugu |
| `POST /api/Public/my/monthly-history` | Kuuväärtuse lisamine (`assetId`, `year`, `month`, `quantity`, `value`) |
| `PUT /api/Public/my/monthly-history/{id}` | Minu kuuväärtuse muutmine (`year`, `month`, `quantity`, `value`) |
| `DELETE /api/Public/my/monthly-history/{id}` | Minu kuuväärtuse kustutamine |

Omaniku kontroll tehakse päringus: teise kasutaja portfelli, vara või kuuväärtuse ID puhul toiming keelatakse ning tema andmeid muuta ei saa. Ühe vara kohta saab samasse kuusse lisada ainult ühe väärtuse; sama portfelli ticker peab olema kordumatu. Vigased või keelatud käsud tagastavad veastaatuse, mitte eduka vastuse.

Ligipääsu käsitsi kontrollimiseks logi sisse `user` ja `admin` kontodega eraldi tokenitega. Mõlema tokeniga kontrolli enda portfelli loomist, nime muutmist ja kustutamist; enda vara lisamist, muutmist ja eemaldamist; ning enda kuuväärtuse lisamist, muutmist ja kustutamist. Proovi sama teha ka teise konto portfelli, vara ja kuuväärtuse ID-dega ning päri teise konto detailandmeid. Teise konto ID-ga toimingud peavad tagastama veastaatuse ega tohi andmeid muuta; enda ID-ga toimingud peavad õnnestuma. Kontrolli ka sama tickeri ja sama vara sama kuu korduvat lisamist (need tuleb tagasi lükata). Tavakasutaja tokeniga peab `GET /api/Portfolios/list` andma 403, admini tokeniga peab see töötama. Ilma tokenita peavad Public päringud andma 401.
