'use strict';

// REALMWIDE country catalogue.
// Scope: 193 UN member states plus the Holy See and the State of Palestine.
// Country metadata is not evidence that a playable map exists for that country.
// Names and ISO codes are derived from the mledoze/countries public dataset.

const COUNTRIES = Object.freeze([
  {
    "code": "AF",
    "iso3": "AFG",
    "name": "Afghanistan",
    "region": "Asia",
    "subregion": "Southern Asia",
    "capital": "Kabul"
  },
  {
    "code": "AL",
    "iso3": "ALB",
    "name": "Albania",
    "region": "Europe",
    "subregion": "Southeast Europe",
    "capital": "Tirana"
  },
  {
    "code": "DZ",
    "iso3": "DZA",
    "name": "Algeria",
    "region": "Africa",
    "subregion": "Northern Africa",
    "capital": "Algiers"
  },
  {
    "code": "AD",
    "iso3": "AND",
    "name": "Andorra",
    "region": "Europe",
    "subregion": "Southern Europe",
    "capital": "Andorra la Vella"
  },
  {
    "code": "AO",
    "iso3": "AGO",
    "name": "Angola",
    "region": "Africa",
    "subregion": "Middle Africa",
    "capital": "Luanda"
  },
  {
    "code": "AG",
    "iso3": "ATG",
    "name": "Antigua and Barbuda",
    "region": "Americas",
    "subregion": "Caribbean",
    "capital": "Saint John's"
  },
  {
    "code": "AR",
    "iso3": "ARG",
    "name": "Argentina",
    "region": "Americas",
    "subregion": "South America",
    "capital": "Buenos Aires"
  },
  {
    "code": "AM",
    "iso3": "ARM",
    "name": "Armenia",
    "region": "Asia",
    "subregion": "Western Asia",
    "capital": "Yerevan"
  },
  {
    "code": "AU",
    "iso3": "AUS",
    "name": "Australia",
    "region": "Oceania",
    "subregion": "Australia and New Zealand",
    "capital": "Canberra"
  },
  {
    "code": "AT",
    "iso3": "AUT",
    "name": "Austria",
    "region": "Europe",
    "subregion": "Central Europe",
    "capital": "Vienna"
  },
  {
    "code": "AZ",
    "iso3": "AZE",
    "name": "Azerbaijan",
    "region": "Asia",
    "subregion": "Western Asia",
    "capital": "Baku"
  },
  {
    "code": "BS",
    "iso3": "BHS",
    "name": "Bahamas",
    "region": "Americas",
    "subregion": "Caribbean",
    "capital": "Nassau"
  },
  {
    "code": "BH",
    "iso3": "BHR",
    "name": "Bahrain",
    "region": "Asia",
    "subregion": "Western Asia",
    "capital": "Manama"
  },
  {
    "code": "BD",
    "iso3": "BGD",
    "name": "Bangladesh",
    "region": "Asia",
    "subregion": "Southern Asia",
    "capital": "Dhaka"
  },
  {
    "code": "BB",
    "iso3": "BRB",
    "name": "Barbados",
    "region": "Americas",
    "subregion": "Caribbean",
    "capital": "Bridgetown"
  },
  {
    "code": "BY",
    "iso3": "BLR",
    "name": "Belarus",
    "region": "Europe",
    "subregion": "Eastern Europe",
    "capital": "Minsk"
  },
  {
    "code": "BE",
    "iso3": "BEL",
    "name": "Belgium",
    "region": "Europe",
    "subregion": "Western Europe",
    "capital": "Brussels"
  },
  {
    "code": "BZ",
    "iso3": "BLZ",
    "name": "Belize",
    "region": "Americas",
    "subregion": "Central America",
    "capital": "Belmopan"
  },
  {
    "code": "BJ",
    "iso3": "BEN",
    "name": "Benin",
    "region": "Africa",
    "subregion": "Western Africa",
    "capital": "Porto-Novo"
  },
  {
    "code": "BT",
    "iso3": "BTN",
    "name": "Bhutan",
    "region": "Asia",
    "subregion": "Southern Asia",
    "capital": "Thimphu"
  },
  {
    "code": "BO",
    "iso3": "BOL",
    "name": "Bolivia",
    "region": "Americas",
    "subregion": "South America",
    "capital": "Sucre"
  },
  {
    "code": "BA",
    "iso3": "BIH",
    "name": "Bosnia and Herzegovina",
    "region": "Europe",
    "subregion": "Southeast Europe",
    "capital": "Sarajevo"
  },
  {
    "code": "BW",
    "iso3": "BWA",
    "name": "Botswana",
    "region": "Africa",
    "subregion": "Southern Africa",
    "capital": "Gaborone"
  },
  {
    "code": "BR",
    "iso3": "BRA",
    "name": "Brazil",
    "region": "Americas",
    "subregion": "South America",
    "capital": "Brasília"
  },
  {
    "code": "BN",
    "iso3": "BRN",
    "name": "Brunei",
    "region": "Asia",
    "subregion": "South-Eastern Asia",
    "capital": "Bandar Seri Begawan"
  },
  {
    "code": "BG",
    "iso3": "BGR",
    "name": "Bulgaria",
    "region": "Europe",
    "subregion": "Southeast Europe",
    "capital": "Sofia"
  },
  {
    "code": "BF",
    "iso3": "BFA",
    "name": "Burkina Faso",
    "region": "Africa",
    "subregion": "Western Africa",
    "capital": "Ouagadougou"
  },
  {
    "code": "BI",
    "iso3": "BDI",
    "name": "Burundi",
    "region": "Africa",
    "subregion": "Eastern Africa",
    "capital": "Gitega"
  },
  {
    "code": "KH",
    "iso3": "KHM",
    "name": "Cambodia",
    "region": "Asia",
    "subregion": "South-Eastern Asia",
    "capital": "Phnom Penh"
  },
  {
    "code": "CM",
    "iso3": "CMR",
    "name": "Cameroon",
    "region": "Africa",
    "subregion": "Middle Africa",
    "capital": "Yaoundé"
  },
  {
    "code": "CA",
    "iso3": "CAN",
    "name": "Canada",
    "region": "Americas",
    "subregion": "North America",
    "capital": "Ottawa"
  },
  {
    "code": "CV",
    "iso3": "CPV",
    "name": "Cape Verde",
    "region": "Africa",
    "subregion": "Western Africa",
    "capital": "Praia"
  },
  {
    "code": "CF",
    "iso3": "CAF",
    "name": "Central African Republic",
    "region": "Africa",
    "subregion": "Middle Africa",
    "capital": "Bangui"
  },
  {
    "code": "TD",
    "iso3": "TCD",
    "name": "Chad",
    "region": "Africa",
    "subregion": "Middle Africa",
    "capital": "N'Djamena"
  },
  {
    "code": "CL",
    "iso3": "CHL",
    "name": "Chile",
    "region": "Americas",
    "subregion": "South America",
    "capital": "Santiago"
  },
  {
    "code": "CN",
    "iso3": "CHN",
    "name": "China",
    "region": "Asia",
    "subregion": "Eastern Asia",
    "capital": "Beijing"
  },
  {
    "code": "CO",
    "iso3": "COL",
    "name": "Colombia",
    "region": "Americas",
    "subregion": "South America",
    "capital": "Bogotá"
  },
  {
    "code": "KM",
    "iso3": "COM",
    "name": "Comoros",
    "region": "Africa",
    "subregion": "Eastern Africa",
    "capital": "Moroni"
  },
  {
    "code": "CG",
    "iso3": "COG",
    "name": "Congo",
    "region": "Africa",
    "subregion": "Middle Africa",
    "capital": "Brazzaville"
  },
  {
    "code": "CR",
    "iso3": "CRI",
    "name": "Costa Rica",
    "region": "Americas",
    "subregion": "Central America",
    "capital": "San José"
  },
  {
    "code": "HR",
    "iso3": "HRV",
    "name": "Croatia",
    "region": "Europe",
    "subregion": "Southeast Europe",
    "capital": "Zagreb"
  },
  {
    "code": "CU",
    "iso3": "CUB",
    "name": "Cuba",
    "region": "Americas",
    "subregion": "Caribbean",
    "capital": "Havana"
  },
  {
    "code": "CY",
    "iso3": "CYP",
    "name": "Cyprus",
    "region": "Europe",
    "subregion": "Southern Europe",
    "capital": "Nicosia"
  },
  {
    "code": "CZ",
    "iso3": "CZE",
    "name": "Czechia",
    "region": "Europe",
    "subregion": "Central Europe",
    "capital": "Prague"
  },
  {
    "code": "DK",
    "iso3": "DNK",
    "name": "Denmark",
    "region": "Europe",
    "subregion": "Northern Europe",
    "capital": "Copenhagen"
  },
  {
    "code": "DJ",
    "iso3": "DJI",
    "name": "Djibouti",
    "region": "Africa",
    "subregion": "Eastern Africa",
    "capital": "Djibouti"
  },
  {
    "code": "DM",
    "iso3": "DMA",
    "name": "Dominica",
    "region": "Americas",
    "subregion": "Caribbean",
    "capital": "Roseau"
  },
  {
    "code": "DO",
    "iso3": "DOM",
    "name": "Dominican Republic",
    "region": "Americas",
    "subregion": "Caribbean",
    "capital": "Santo Domingo"
  },
  {
    "code": "CD",
    "iso3": "COD",
    "name": "DR Congo",
    "region": "Africa",
    "subregion": "Middle Africa",
    "capital": "Kinshasa"
  },
  {
    "code": "EC",
    "iso3": "ECU",
    "name": "Ecuador",
    "region": "Americas",
    "subregion": "South America",
    "capital": "Quito"
  },
  {
    "code": "EG",
    "iso3": "EGY",
    "name": "Egypt",
    "region": "Africa",
    "subregion": "Northern Africa",
    "capital": "Cairo"
  },
  {
    "code": "SV",
    "iso3": "SLV",
    "name": "El Salvador",
    "region": "Americas",
    "subregion": "Central America",
    "capital": "San Salvador"
  },
  {
    "code": "GQ",
    "iso3": "GNQ",
    "name": "Equatorial Guinea",
    "region": "Africa",
    "subregion": "Middle Africa",
    "capital": "Ciudad de la Paz"
  },
  {
    "code": "ER",
    "iso3": "ERI",
    "name": "Eritrea",
    "region": "Africa",
    "subregion": "Eastern Africa",
    "capital": "Asmara"
  },
  {
    "code": "EE",
    "iso3": "EST",
    "name": "Estonia",
    "region": "Europe",
    "subregion": "Northern Europe",
    "capital": "Tallinn"
  },
  {
    "code": "SZ",
    "iso3": "SWZ",
    "name": "Eswatini",
    "region": "Africa",
    "subregion": "Southern Africa",
    "capital": "Lobamba"
  },
  {
    "code": "ET",
    "iso3": "ETH",
    "name": "Ethiopia",
    "region": "Africa",
    "subregion": "Eastern Africa",
    "capital": "Addis Ababa"
  },
  {
    "code": "FJ",
    "iso3": "FJI",
    "name": "Fiji",
    "region": "Oceania",
    "subregion": "Melanesia",
    "capital": "Suva"
  },
  {
    "code": "FI",
    "iso3": "FIN",
    "name": "Finland",
    "region": "Europe",
    "subregion": "Northern Europe",
    "capital": "Helsinki"
  },
  {
    "code": "FR",
    "iso3": "FRA",
    "name": "France",
    "region": "Europe",
    "subregion": "Western Europe",
    "capital": "Paris"
  },
  {
    "code": "GA",
    "iso3": "GAB",
    "name": "Gabon",
    "region": "Africa",
    "subregion": "Middle Africa",
    "capital": "Libreville"
  },
  {
    "code": "GM",
    "iso3": "GMB",
    "name": "Gambia",
    "region": "Africa",
    "subregion": "Western Africa",
    "capital": "Banjul"
  },
  {
    "code": "GE",
    "iso3": "GEO",
    "name": "Georgia",
    "region": "Asia",
    "subregion": "Western Asia",
    "capital": "Tbilisi"
  },
  {
    "code": "DE",
    "iso3": "DEU",
    "name": "Germany",
    "region": "Europe",
    "subregion": "Western Europe",
    "capital": "Berlin"
  },
  {
    "code": "GH",
    "iso3": "GHA",
    "name": "Ghana",
    "region": "Africa",
    "subregion": "Western Africa",
    "capital": "Accra"
  },
  {
    "code": "GR",
    "iso3": "GRC",
    "name": "Greece",
    "region": "Europe",
    "subregion": "Southern Europe",
    "capital": "Athens"
  },
  {
    "code": "GD",
    "iso3": "GRD",
    "name": "Grenada",
    "region": "Americas",
    "subregion": "Caribbean",
    "capital": "St. George's"
  },
  {
    "code": "GT",
    "iso3": "GTM",
    "name": "Guatemala",
    "region": "Americas",
    "subregion": "Central America",
    "capital": "Guatemala City"
  },
  {
    "code": "GN",
    "iso3": "GIN",
    "name": "Guinea",
    "region": "Africa",
    "subregion": "Western Africa",
    "capital": "Conakry"
  },
  {
    "code": "GW",
    "iso3": "GNB",
    "name": "Guinea-Bissau",
    "region": "Africa",
    "subregion": "Western Africa",
    "capital": "Bissau"
  },
  {
    "code": "GY",
    "iso3": "GUY",
    "name": "Guyana",
    "region": "Americas",
    "subregion": "South America",
    "capital": "Georgetown"
  },
  {
    "code": "HT",
    "iso3": "HTI",
    "name": "Haiti",
    "region": "Americas",
    "subregion": "Caribbean",
    "capital": "Port-au-Prince"
  },
  {
    "code": "HN",
    "iso3": "HND",
    "name": "Honduras",
    "region": "Americas",
    "subregion": "Central America",
    "capital": "Tegucigalpa"
  },
  {
    "code": "HU",
    "iso3": "HUN",
    "name": "Hungary",
    "region": "Europe",
    "subregion": "Central Europe",
    "capital": "Budapest"
  },
  {
    "code": "IS",
    "iso3": "ISL",
    "name": "Iceland",
    "region": "Europe",
    "subregion": "Northern Europe",
    "capital": "Reykjavik"
  },
  {
    "code": "IN",
    "iso3": "IND",
    "name": "India",
    "region": "Asia",
    "subregion": "Southern Asia",
    "capital": "New Delhi"
  },
  {
    "code": "ID",
    "iso3": "IDN",
    "name": "Indonesia",
    "region": "Asia",
    "subregion": "South-Eastern Asia",
    "capital": "Jakarta"
  },
  {
    "code": "IR",
    "iso3": "IRN",
    "name": "Iran",
    "region": "Asia",
    "subregion": "Southern Asia",
    "capital": "Tehran"
  },
  {
    "code": "IQ",
    "iso3": "IRQ",
    "name": "Iraq",
    "region": "Asia",
    "subregion": "Western Asia",
    "capital": "Baghdad"
  },
  {
    "code": "IE",
    "iso3": "IRL",
    "name": "Ireland",
    "region": "Europe",
    "subregion": "Northern Europe",
    "capital": "Dublin"
  },
  {
    "code": "IL",
    "iso3": "ISR",
    "name": "Israel",
    "region": "Asia",
    "subregion": "Western Asia",
    "capital": "Jerusalem"
  },
  {
    "code": "IT",
    "iso3": "ITA",
    "name": "Italy",
    "region": "Europe",
    "subregion": "Southern Europe",
    "capital": "Rome"
  },
  {
    "code": "CI",
    "iso3": "CIV",
    "name": "Ivory Coast",
    "region": "Africa",
    "subregion": "Western Africa",
    "capital": "Yamoussoukro"
  },
  {
    "code": "JM",
    "iso3": "JAM",
    "name": "Jamaica",
    "region": "Americas",
    "subregion": "Caribbean",
    "capital": "Kingston"
  },
  {
    "code": "JP",
    "iso3": "JPN",
    "name": "Japan",
    "region": "Asia",
    "subregion": "Eastern Asia",
    "capital": "Tokyo"
  },
  {
    "code": "JO",
    "iso3": "JOR",
    "name": "Jordan",
    "region": "Asia",
    "subregion": "Western Asia",
    "capital": "Amman"
  },
  {
    "code": "KZ",
    "iso3": "KAZ",
    "name": "Kazakhstan",
    "region": "Asia",
    "subregion": "Central Asia",
    "capital": "Astana"
  },
  {
    "code": "KE",
    "iso3": "KEN",
    "name": "Kenya",
    "region": "Africa",
    "subregion": "Eastern Africa",
    "capital": "Nairobi"
  },
  {
    "code": "KI",
    "iso3": "KIR",
    "name": "Kiribati",
    "region": "Oceania",
    "subregion": "Micronesia",
    "capital": "South Tarawa"
  },
  {
    "code": "KW",
    "iso3": "KWT",
    "name": "Kuwait",
    "region": "Asia",
    "subregion": "Western Asia",
    "capital": "Kuwait City"
  },
  {
    "code": "KG",
    "iso3": "KGZ",
    "name": "Kyrgyzstan",
    "region": "Asia",
    "subregion": "Central Asia",
    "capital": "Bishkek"
  },
  {
    "code": "LA",
    "iso3": "LAO",
    "name": "Laos",
    "region": "Asia",
    "subregion": "South-Eastern Asia",
    "capital": "Vientiane"
  },
  {
    "code": "LV",
    "iso3": "LVA",
    "name": "Latvia",
    "region": "Europe",
    "subregion": "Northern Europe",
    "capital": "Riga"
  },
  {
    "code": "LB",
    "iso3": "LBN",
    "name": "Lebanon",
    "region": "Asia",
    "subregion": "Western Asia",
    "capital": "Beirut"
  },
  {
    "code": "LS",
    "iso3": "LSO",
    "name": "Lesotho",
    "region": "Africa",
    "subregion": "Southern Africa",
    "capital": "Maseru"
  },
  {
    "code": "LR",
    "iso3": "LBR",
    "name": "Liberia",
    "region": "Africa",
    "subregion": "Western Africa",
    "capital": "Monrovia"
  },
  {
    "code": "LY",
    "iso3": "LBY",
    "name": "Libya",
    "region": "Africa",
    "subregion": "Northern Africa",
    "capital": "Tripoli"
  },
  {
    "code": "LI",
    "iso3": "LIE",
    "name": "Liechtenstein",
    "region": "Europe",
    "subregion": "Western Europe",
    "capital": "Vaduz"
  },
  {
    "code": "LT",
    "iso3": "LTU",
    "name": "Lithuania",
    "region": "Europe",
    "subregion": "Northern Europe",
    "capital": "Vilnius"
  },
  {
    "code": "LU",
    "iso3": "LUX",
    "name": "Luxembourg",
    "region": "Europe",
    "subregion": "Western Europe",
    "capital": "Luxembourg"
  },
  {
    "code": "MG",
    "iso3": "MDG",
    "name": "Madagascar",
    "region": "Africa",
    "subregion": "Eastern Africa",
    "capital": "Antananarivo"
  },
  {
    "code": "MW",
    "iso3": "MWI",
    "name": "Malawi",
    "region": "Africa",
    "subregion": "Eastern Africa",
    "capital": "Lilongwe"
  },
  {
    "code": "MY",
    "iso3": "MYS",
    "name": "Malaysia",
    "region": "Asia",
    "subregion": "South-Eastern Asia",
    "capital": "Kuala Lumpur"
  },
  {
    "code": "MV",
    "iso3": "MDV",
    "name": "Maldives",
    "region": "Asia",
    "subregion": "Southern Asia",
    "capital": "Malé"
  },
  {
    "code": "ML",
    "iso3": "MLI",
    "name": "Mali",
    "region": "Africa",
    "subregion": "Western Africa",
    "capital": "Bamako"
  },
  {
    "code": "MT",
    "iso3": "MLT",
    "name": "Malta",
    "region": "Europe",
    "subregion": "Southern Europe",
    "capital": "Valletta"
  },
  {
    "code": "MH",
    "iso3": "MHL",
    "name": "Marshall Islands",
    "region": "Oceania",
    "subregion": "Micronesia",
    "capital": "Majuro"
  },
  {
    "code": "MR",
    "iso3": "MRT",
    "name": "Mauritania",
    "region": "Africa",
    "subregion": "Western Africa",
    "capital": "Nouakchott"
  },
  {
    "code": "MU",
    "iso3": "MUS",
    "name": "Mauritius",
    "region": "Africa",
    "subregion": "Eastern Africa",
    "capital": "Port Louis"
  },
  {
    "code": "MX",
    "iso3": "MEX",
    "name": "Mexico",
    "region": "Americas",
    "subregion": "North America",
    "capital": "Mexico City"
  },
  {
    "code": "FM",
    "iso3": "FSM",
    "name": "Micronesia",
    "region": "Oceania",
    "subregion": "Micronesia",
    "capital": "Palikir"
  },
  {
    "code": "MD",
    "iso3": "MDA",
    "name": "Moldova",
    "region": "Europe",
    "subregion": "Eastern Europe",
    "capital": "Chișinău"
  },
  {
    "code": "MC",
    "iso3": "MCO",
    "name": "Monaco",
    "region": "Europe",
    "subregion": "Western Europe",
    "capital": "Monaco"
  },
  {
    "code": "MN",
    "iso3": "MNG",
    "name": "Mongolia",
    "region": "Asia",
    "subregion": "Eastern Asia",
    "capital": "Ulan Bator"
  },
  {
    "code": "ME",
    "iso3": "MNE",
    "name": "Montenegro",
    "region": "Europe",
    "subregion": "Southeast Europe",
    "capital": "Podgorica"
  },
  {
    "code": "MA",
    "iso3": "MAR",
    "name": "Morocco",
    "region": "Africa",
    "subregion": "Northern Africa",
    "capital": "Rabat"
  },
  {
    "code": "MZ",
    "iso3": "MOZ",
    "name": "Mozambique",
    "region": "Africa",
    "subregion": "Eastern Africa",
    "capital": "Maputo"
  },
  {
    "code": "MM",
    "iso3": "MMR",
    "name": "Myanmar",
    "region": "Asia",
    "subregion": "South-Eastern Asia",
    "capital": "Naypyidaw"
  },
  {
    "code": "NA",
    "iso3": "NAM",
    "name": "Namibia",
    "region": "Africa",
    "subregion": "Southern Africa",
    "capital": "Windhoek"
  },
  {
    "code": "NR",
    "iso3": "NRU",
    "name": "Nauru",
    "region": "Oceania",
    "subregion": "Micronesia",
    "capital": "Yaren"
  },
  {
    "code": "NP",
    "iso3": "NPL",
    "name": "Nepal",
    "region": "Asia",
    "subregion": "Southern Asia",
    "capital": "Kathmandu"
  },
  {
    "code": "NL",
    "iso3": "NLD",
    "name": "Netherlands",
    "region": "Europe",
    "subregion": "Western Europe",
    "capital": "Amsterdam"
  },
  {
    "code": "NZ",
    "iso3": "NZL",
    "name": "New Zealand",
    "region": "Oceania",
    "subregion": "Australia and New Zealand",
    "capital": "Wellington"
  },
  {
    "code": "NI",
    "iso3": "NIC",
    "name": "Nicaragua",
    "region": "Americas",
    "subregion": "Central America",
    "capital": "Managua"
  },
  {
    "code": "NE",
    "iso3": "NER",
    "name": "Niger",
    "region": "Africa",
    "subregion": "Western Africa",
    "capital": "Niamey"
  },
  {
    "code": "NG",
    "iso3": "NGA",
    "name": "Nigeria",
    "region": "Africa",
    "subregion": "Western Africa",
    "capital": "Abuja"
  },
  {
    "code": "KP",
    "iso3": "PRK",
    "name": "North Korea",
    "region": "Asia",
    "subregion": "Eastern Asia",
    "capital": "Pyongyang"
  },
  {
    "code": "MK",
    "iso3": "MKD",
    "name": "North Macedonia",
    "region": "Europe",
    "subregion": "Southeast Europe",
    "capital": "Skopje"
  },
  {
    "code": "NO",
    "iso3": "NOR",
    "name": "Norway",
    "region": "Europe",
    "subregion": "Northern Europe",
    "capital": "Oslo"
  },
  {
    "code": "OM",
    "iso3": "OMN",
    "name": "Oman",
    "region": "Asia",
    "subregion": "Western Asia",
    "capital": "Muscat"
  },
  {
    "code": "PK",
    "iso3": "PAK",
    "name": "Pakistan",
    "region": "Asia",
    "subregion": "Southern Asia",
    "capital": "Islamabad"
  },
  {
    "code": "PW",
    "iso3": "PLW",
    "name": "Palau",
    "region": "Oceania",
    "subregion": "Micronesia",
    "capital": "Ngerulmud"
  },
  {
    "code": "PS",
    "iso3": "PSE",
    "name": "Palestine",
    "region": "Asia",
    "subregion": "Western Asia",
    "capital": "Ramallah"
  },
  {
    "code": "PA",
    "iso3": "PAN",
    "name": "Panama",
    "region": "Americas",
    "subregion": "Central America",
    "capital": "Panama City"
  },
  {
    "code": "PG",
    "iso3": "PNG",
    "name": "Papua New Guinea",
    "region": "Oceania",
    "subregion": "Melanesia",
    "capital": "Port Moresby"
  },
  {
    "code": "PY",
    "iso3": "PRY",
    "name": "Paraguay",
    "region": "Americas",
    "subregion": "South America",
    "capital": "Asunción"
  },
  {
    "code": "PE",
    "iso3": "PER",
    "name": "Peru",
    "region": "Americas",
    "subregion": "South America",
    "capital": "Lima"
  },
  {
    "code": "PH",
    "iso3": "PHL",
    "name": "Philippines",
    "region": "Asia",
    "subregion": "South-Eastern Asia",
    "capital": "Manila"
  },
  {
    "code": "PL",
    "iso3": "POL",
    "name": "Poland",
    "region": "Europe",
    "subregion": "Central Europe",
    "capital": "Warsaw"
  },
  {
    "code": "PT",
    "iso3": "PRT",
    "name": "Portugal",
    "region": "Europe",
    "subregion": "Southern Europe",
    "capital": "Lisbon"
  },
  {
    "code": "QA",
    "iso3": "QAT",
    "name": "Qatar",
    "region": "Asia",
    "subregion": "Western Asia",
    "capital": "Doha"
  },
  {
    "code": "RO",
    "iso3": "ROU",
    "name": "Romania",
    "region": "Europe",
    "subregion": "Southeast Europe",
    "capital": "Bucharest"
  },
  {
    "code": "RU",
    "iso3": "RUS",
    "name": "Russia",
    "region": "Europe",
    "subregion": "Eastern Europe",
    "capital": "Moscow"
  },
  {
    "code": "RW",
    "iso3": "RWA",
    "name": "Rwanda",
    "region": "Africa",
    "subregion": "Eastern Africa",
    "capital": "Kigali"
  },
  {
    "code": "KN",
    "iso3": "KNA",
    "name": "Saint Kitts and Nevis",
    "region": "Americas",
    "subregion": "Caribbean",
    "capital": "Basseterre"
  },
  {
    "code": "LC",
    "iso3": "LCA",
    "name": "Saint Lucia",
    "region": "Americas",
    "subregion": "Caribbean",
    "capital": "Castries"
  },
  {
    "code": "VC",
    "iso3": "VCT",
    "name": "Saint Vincent and the Grenadines",
    "region": "Americas",
    "subregion": "Caribbean",
    "capital": "Kingstown"
  },
  {
    "code": "WS",
    "iso3": "WSM",
    "name": "Samoa",
    "region": "Oceania",
    "subregion": "Polynesia",
    "capital": "Apia"
  },
  {
    "code": "SM",
    "iso3": "SMR",
    "name": "San Marino",
    "region": "Europe",
    "subregion": "Southern Europe",
    "capital": "City of San Marino"
  },
  {
    "code": "ST",
    "iso3": "STP",
    "name": "São Tomé and Príncipe",
    "region": "Africa",
    "subregion": "Middle Africa",
    "capital": "São Tomé"
  },
  {
    "code": "SA",
    "iso3": "SAU",
    "name": "Saudi Arabia",
    "region": "Asia",
    "subregion": "Western Asia",
    "capital": "Riyadh"
  },
  {
    "code": "SN",
    "iso3": "SEN",
    "name": "Senegal",
    "region": "Africa",
    "subregion": "Western Africa",
    "capital": "Dakar"
  },
  {
    "code": "RS",
    "iso3": "SRB",
    "name": "Serbia",
    "region": "Europe",
    "subregion": "Southeast Europe",
    "capital": "Belgrade"
  },
  {
    "code": "SC",
    "iso3": "SYC",
    "name": "Seychelles",
    "region": "Africa",
    "subregion": "Eastern Africa",
    "capital": "Victoria"
  },
  {
    "code": "SL",
    "iso3": "SLE",
    "name": "Sierra Leone",
    "region": "Africa",
    "subregion": "Western Africa",
    "capital": "Freetown"
  },
  {
    "code": "SG",
    "iso3": "SGP",
    "name": "Singapore",
    "region": "Asia",
    "subregion": "South-Eastern Asia",
    "capital": "Singapore"
  },
  {
    "code": "SK",
    "iso3": "SVK",
    "name": "Slovakia",
    "region": "Europe",
    "subregion": "Central Europe",
    "capital": "Bratislava"
  },
  {
    "code": "SI",
    "iso3": "SVN",
    "name": "Slovenia",
    "region": "Europe",
    "subregion": "Central Europe",
    "capital": "Ljubljana"
  },
  {
    "code": "SB",
    "iso3": "SLB",
    "name": "Solomon Islands",
    "region": "Oceania",
    "subregion": "Melanesia",
    "capital": "Honiara"
  },
  {
    "code": "SO",
    "iso3": "SOM",
    "name": "Somalia",
    "region": "Africa",
    "subregion": "Eastern Africa",
    "capital": "Mogadishu"
  },
  {
    "code": "ZA",
    "iso3": "ZAF",
    "name": "South Africa",
    "region": "Africa",
    "subregion": "Southern Africa",
    "capital": "Pretoria"
  },
  {
    "code": "KR",
    "iso3": "KOR",
    "name": "South Korea",
    "region": "Asia",
    "subregion": "Eastern Asia",
    "capital": "Seoul"
  },
  {
    "code": "SS",
    "iso3": "SSD",
    "name": "South Sudan",
    "region": "Africa",
    "subregion": "Middle Africa",
    "capital": "Juba"
  },
  {
    "code": "ES",
    "iso3": "ESP",
    "name": "Spain",
    "region": "Europe",
    "subregion": "Southern Europe",
    "capital": "Madrid"
  },
  {
    "code": "LK",
    "iso3": "LKA",
    "name": "Sri Lanka",
    "region": "Asia",
    "subregion": "Southern Asia",
    "capital": "Colombo"
  },
  {
    "code": "SD",
    "iso3": "SDN",
    "name": "Sudan",
    "region": "Africa",
    "subregion": "Northern Africa",
    "capital": "Khartoum"
  },
  {
    "code": "SR",
    "iso3": "SUR",
    "name": "Suriname",
    "region": "Americas",
    "subregion": "South America",
    "capital": "Paramaribo"
  },
  {
    "code": "SE",
    "iso3": "SWE",
    "name": "Sweden",
    "region": "Europe",
    "subregion": "Northern Europe",
    "capital": "Stockholm"
  },
  {
    "code": "CH",
    "iso3": "CHE",
    "name": "Switzerland",
    "region": "Europe",
    "subregion": "Western Europe",
    "capital": "Bern"
  },
  {
    "code": "SY",
    "iso3": "SYR",
    "name": "Syria",
    "region": "Asia",
    "subregion": "Western Asia",
    "capital": "Damascus"
  },
  {
    "code": "TJ",
    "iso3": "TJK",
    "name": "Tajikistan",
    "region": "Asia",
    "subregion": "Central Asia",
    "capital": "Dushanbe"
  },
  {
    "code": "TZ",
    "iso3": "TZA",
    "name": "Tanzania",
    "region": "Africa",
    "subregion": "Eastern Africa",
    "capital": "Dodoma"
  },
  {
    "code": "TH",
    "iso3": "THA",
    "name": "Thailand",
    "region": "Asia",
    "subregion": "South-Eastern Asia",
    "capital": "Bangkok"
  },
  {
    "code": "TL",
    "iso3": "TLS",
    "name": "Timor-Leste",
    "region": "Asia",
    "subregion": "South-Eastern Asia",
    "capital": "Dili"
  },
  {
    "code": "TG",
    "iso3": "TGO",
    "name": "Togo",
    "region": "Africa",
    "subregion": "Western Africa",
    "capital": "Lomé"
  },
  {
    "code": "TO",
    "iso3": "TON",
    "name": "Tonga",
    "region": "Oceania",
    "subregion": "Polynesia",
    "capital": "Nuku'alofa"
  },
  {
    "code": "TT",
    "iso3": "TTO",
    "name": "Trinidad and Tobago",
    "region": "Americas",
    "subregion": "Caribbean",
    "capital": "Port of Spain"
  },
  {
    "code": "TN",
    "iso3": "TUN",
    "name": "Tunisia",
    "region": "Africa",
    "subregion": "Northern Africa",
    "capital": "Tunis"
  },
  {
    "code": "TR",
    "iso3": "TUR",
    "name": "Türkiye",
    "region": "Asia",
    "subregion": "Western Asia",
    "capital": "Ankara"
  },
  {
    "code": "TM",
    "iso3": "TKM",
    "name": "Turkmenistan",
    "region": "Asia",
    "subregion": "Central Asia",
    "capital": "Ashgabat"
  },
  {
    "code": "TV",
    "iso3": "TUV",
    "name": "Tuvalu",
    "region": "Oceania",
    "subregion": "Polynesia",
    "capital": "Funafuti"
  },
  {
    "code": "UG",
    "iso3": "UGA",
    "name": "Uganda",
    "region": "Africa",
    "subregion": "Eastern Africa",
    "capital": "Kampala"
  },
  {
    "code": "UA",
    "iso3": "UKR",
    "name": "Ukraine",
    "region": "Europe",
    "subregion": "Eastern Europe",
    "capital": "Kyiv"
  },
  {
    "code": "AE",
    "iso3": "ARE",
    "name": "United Arab Emirates",
    "region": "Asia",
    "subregion": "Western Asia",
    "capital": "Abu Dhabi"
  },
  {
    "code": "GB",
    "iso3": "GBR",
    "name": "United Kingdom",
    "region": "Europe",
    "subregion": "Northern Europe",
    "capital": "London"
  },
  {
    "code": "US",
    "iso3": "USA",
    "name": "United States",
    "region": "Americas",
    "subregion": "North America",
    "capital": "Washington D.C."
  },
  {
    "code": "UY",
    "iso3": "URY",
    "name": "Uruguay",
    "region": "Americas",
    "subregion": "South America",
    "capital": "Montevideo"
  },
  {
    "code": "UZ",
    "iso3": "UZB",
    "name": "Uzbekistan",
    "region": "Asia",
    "subregion": "Central Asia",
    "capital": "Tashkent"
  },
  {
    "code": "VU",
    "iso3": "VUT",
    "name": "Vanuatu",
    "region": "Oceania",
    "subregion": "Melanesia",
    "capital": "Port Vila"
  },
  {
    "code": "VA",
    "iso3": "VAT",
    "name": "Vatican City",
    "region": "Europe",
    "subregion": "Southern Europe",
    "capital": "Vatican City"
  },
  {
    "code": "VE",
    "iso3": "VEN",
    "name": "Venezuela",
    "region": "Americas",
    "subregion": "South America",
    "capital": "Caracas"
  },
  {
    "code": "VN",
    "iso3": "VNM",
    "name": "Vietnam",
    "region": "Asia",
    "subregion": "South-Eastern Asia",
    "capital": "Hanoi"
  },
  {
    "code": "YE",
    "iso3": "YEM",
    "name": "Yemen",
    "region": "Asia",
    "subregion": "Western Asia",
    "capital": "Sana'a"
  },
  {
    "code": "ZM",
    "iso3": "ZMB",
    "name": "Zambia",
    "region": "Africa",
    "subregion": "Eastern Africa",
    "capital": "Lusaka"
  },
  {
    "code": "ZW",
    "iso3": "ZWE",
    "name": "Zimbabwe",
    "region": "Africa",
    "subregion": "Eastern Africa",
    "capital": "Harare"
  }
].map(country => Object.freeze(country)));
const COUNTRY_BY_CODE = new Map(COUNTRIES.map(country => [country.code, country]));

function listCountries(options = {}) {
  const region = typeof options.region === 'string' ? options.region.trim().toLowerCase() : '';
  const search = typeof options.search === 'string' ? options.search.trim().toLowerCase() : '';
  return COUNTRIES.filter(country =>
    (!region || country.region.toLowerCase() === region) &&
    (!search || country.name.toLowerCase().includes(search) ||
      country.code.toLowerCase() === search ||
      country.iso3.toLowerCase() === search)
  );
}

function getCountry(code) {
  if (typeof code !== 'string') return null;
  return COUNTRY_BY_CODE.get(code.trim().toUpperCase()) || null;
}

module.exports = Object.freeze({
  COUNTRY_COUNT: COUNTRIES.length,
  COUNTRIES,
  listCountries,
  getCountry
});
