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
| `DELETE /api/Public/my/portfolios/{id}` | Minu portfelli kustutamine |
| `GET /api/Public/asset-classes` | Avalike varaklasside loetelu |
| `POST /api/Public/my/portfolios/{id}/assets` | Vara lisamine (`name`, `ticker`, `assetClassId`) |
| `DELETE /api/Public/my/assets/{id}` | Minu vara eemaldamine |
| `GET /api/Public/my/monthly-history` | Minu kuuväärtuste ajalugu |
| `POST /api/Public/my/monthly-history` | Kuuväärtuse lisamine (`assetId`, `year`, `month`, `quantity`, `value`) |

Omaniku kontroll tehakse päringus: teise kasutaja portfelli või vara ID puhul tagastatakse tulemust ei leitud ning tema andmeid muuta ei saa. Ühe vara kohta saab samasse kuusse lisada ainult ühe väärtuse; sama portfelli ticker peab olema kordumatu.

Ligipääsu käsitsi kontrollimiseks logi sisse `user` ja `admin` kontodega eraldi tokenitega. Kummagi tokeniga vaata enda portfelle ja kuuväärtusi, seejärel proovi teise konto portfelli ja vara ID-dega detaili pärida, vara kustutada ning kuuväärtust lisada. Teise konto ID-ga päringud peavad ebaõnnestuma; enda ID-ga toimingud peavad õnnestuma. Tavakasutaja tokeniga peab `GET /api/Portfolios/list` andma 403, admini tokeniga peab see töötama.
