-- ============================================================
-- DOSConsult - samlet opbygning af databasen (Epic A, Epic B og Epic C)
-- Pensumversion: kun SQL fra undervisningen (DDL, DML, DQL, procedurer,
-- transaktioner, GRANT). Procedurenavne, parametre, kolonner og fejlnumre
-- er de samme som i DOSConsult_Opbyg.sql, saa C#-koden er uaendret.
--
-- Koer HELE scriptet i SSMS (Ctrl+A, Execute) paa en maskine UDEN databasen.
-- Findes DOSConsult allerede, saa slet den foerst i en separat query:
--   USE master;
--   ALTER DATABASE DOSConsult SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
--   DROP DATABASE DOSConsult;
-- Tekstrensning (trim, tom tekst til NULL) sker i C#-modellerne.
-- ============================================================

USE master;
GO

CREATE DATABASE DOSConsult;
GO

USE DOSConsult;
GO

-- Sikkerhed: lykkedes det ikke at aabne DOSConsult, stoppes alt, saa intet bygges i en forkert database
IF DB_NAME() <> N'DOSConsult'
BEGIN
    RAISERROR(N'STOP: DOSConsult kunne ikke aabnes. Intet er bygget.', 16, 1);
    SET NOEXEC ON;
END
GO

CREATE SCHEMA app;
GO

-- ------------------------------------------------------------
-- TABELLER
-- ------------------------------------------------------------

-- Postnummer -> by (et postnummer har én by)
CREATE TABLE dbo.PostalCode (
        PostalCode NVARCHAR(4) NOT NULL CONSTRAINT PK_PostalCode PRIMARY KEY,
        City       NVARCHAR(50) NOT NULL
    );
GO

-- Alle danske postnumre og byer (PostNord, postnummerfil af 17-10-2020, hentet via pakken dk-postals).
-- Firmapostnumre (0783-0785) og 0960 "Udland" er udeladt, da de ikke er byer.
INSERT INTO dbo.PostalCode (PostalCode, City)
VALUES
    (N'0800', N'Høje Taastrup'),
    (N'0900', N'København C'),
    (N'0913', N'Københavns Pakkecent'),
    (N'0914', N'Københavns Pakkecent'),
    (N'0917', N'Københavns Pakkecent'),
    (N'0999', N'København C'),
    (N'1000', N'København K'),
    (N'1050', N'København K'),
    (N'1051', N'København K'),
    (N'1052', N'København K'),
    (N'1053', N'København K'),
    (N'1054', N'København K'),
    (N'1055', N'København K'),
    (N'1056', N'København K'),
    (N'1057', N'København K'),
    (N'1058', N'København K'),
    (N'1059', N'København K'),
    (N'1060', N'København K'),
    (N'1061', N'København K'),
    (N'1062', N'København K'),
    (N'1063', N'København K'),
    (N'1064', N'København K'),
    (N'1065', N'København K'),
    (N'1066', N'København K'),
    (N'1067', N'København K'),
    (N'1068', N'København K'),
    (N'1069', N'København K'),
    (N'1070', N'København K'),
    (N'1071', N'København K'),
    (N'1072', N'København K'),
    (N'1073', N'København K'),
    (N'1074', N'København K'),
    (N'1092', N'København K'),
    (N'1093', N'København K'),
    (N'1095', N'København K'),
    (N'1098', N'København K'),
    (N'1100', N'København K'),
    (N'1101', N'København K'),
    (N'1102', N'København K'),
    (N'1103', N'København K'),
    (N'1104', N'København K'),
    (N'1105', N'København K'),
    (N'1106', N'København K'),
    (N'1107', N'København K'),
    (N'1110', N'København K'),
    (N'1111', N'København K'),
    (N'1112', N'København K'),
    (N'1113', N'København K'),
    (N'1114', N'København K'),
    (N'1115', N'København K'),
    (N'1116', N'København K'),
    (N'1117', N'København K'),
    (N'1118', N'København K'),
    (N'1119', N'København K'),
    (N'1120', N'København K'),
    (N'1121', N'København K'),
    (N'1122', N'København K'),
    (N'1123', N'København K'),
    (N'1124', N'København K'),
    (N'1125', N'København K'),
    (N'1126', N'København K'),
    (N'1127', N'København K'),
    (N'1128', N'København K'),
    (N'1129', N'København K'),
    (N'1130', N'København K'),
    (N'1131', N'København K'),
    (N'1140', N'København K'),
    (N'1147', N'København K'),
    (N'1148', N'København K'),
    (N'1150', N'København K'),
    (N'1151', N'København K'),
    (N'1152', N'København K'),
    (N'1153', N'København K'),
    (N'1154', N'København K'),
    (N'1155', N'København K'),
    (N'1156', N'København K'),
    (N'1157', N'København K'),
    (N'1158', N'København K'),
    (N'1159', N'København K'),
    (N'1160', N'København K'),
    (N'1161', N'København K'),
    (N'1162', N'København K'),
    (N'1164', N'København K'),
    (N'1165', N'København K'),
    (N'1166', N'København K'),
    (N'1167', N'København K'),
    (N'1168', N'København K'),
    (N'1169', N'København K'),
    (N'1170', N'København K'),
    (N'1171', N'København K'),
    (N'1172', N'København K'),
    (N'1173', N'København K'),
    (N'1174', N'København K'),
    (N'1175', N'København K'),
    (N'1200', N'København K'),
    (N'1201', N'København K'),
    (N'1202', N'København K'),
    (N'1203', N'København K'),
    (N'1204', N'København K'),
    (N'1205', N'København K'),
    (N'1206', N'København K'),
    (N'1207', N'København K'),
    (N'1208', N'København K'),
    (N'1209', N'København K'),
    (N'1210', N'København K'),
    (N'1211', N'København K'),
    (N'1213', N'København K'),
    (N'1214', N'København K'),
    (N'1215', N'København K'),
    (N'1216', N'København K'),
    (N'1217', N'København K'),
    (N'1218', N'København K'),
    (N'1219', N'København K'),
    (N'1220', N'København K'),
    (N'1221', N'København K'),
    (N'1240', N'København K'),
    (N'1250', N'København K'),
    (N'1251', N'København K'),
    (N'1252', N'København K'),
    (N'1253', N'København K'),
    (N'1254', N'København K'),
    (N'1255', N'København K'),
    (N'1256', N'København K'),
    (N'1257', N'København K'),
    (N'1259', N'København K'),
    (N'1260', N'København K'),
    (N'1261', N'København K'),
    (N'1263', N'København K'),
    (N'1264', N'København K'),
    (N'1265', N'København K'),
    (N'1266', N'København K'),
    (N'1267', N'København K'),
    (N'1268', N'København K'),
    (N'1270', N'København K'),
    (N'1271', N'København K'),
    (N'1300', N'København K'),
    (N'1301', N'København K'),
    (N'1302', N'København K'),
    (N'1303', N'København K'),
    (N'1304', N'København K'),
    (N'1306', N'København K'),
    (N'1307', N'København K'),
    (N'1308', N'København K'),
    (N'1309', N'København K'),
    (N'1310', N'København K'),
    (N'1311', N'København K'),
    (N'1312', N'København K'),
    (N'1313', N'København K'),
    (N'1314', N'København K'),
    (N'1315', N'København K'),
    (N'1316', N'København K'),
    (N'1317', N'København K'),
    (N'1318', N'København K'),
    (N'1319', N'København K'),
    (N'1320', N'København K'),
    (N'1321', N'København K'),
    (N'1322', N'København K'),
    (N'1323', N'København K'),
    (N'1324', N'København K'),
    (N'1325', N'København K'),
    (N'1326', N'København K'),
    (N'1327', N'København K'),
    (N'1328', N'København K'),
    (N'1329', N'København K'),
    (N'1350', N'København K'),
    (N'1352', N'København K'),
    (N'1353', N'København K'),
    (N'1354', N'København K'),
    (N'1355', N'København K'),
    (N'1356', N'København K'),
    (N'1357', N'København K'),
    (N'1358', N'København K'),
    (N'1359', N'København K'),
    (N'1360', N'København K'),
    (N'1361', N'København K'),
    (N'1362', N'København K'),
    (N'1363', N'København K'),
    (N'1364', N'København K'),
    (N'1365', N'København K'),
    (N'1366', N'København K'),
    (N'1367', N'København K'),
    (N'1368', N'København K'),
    (N'1369', N'København K'),
    (N'1370', N'København K'),
    (N'1371', N'København K'),
    (N'1400', N'København K'),
    (N'1401', N'København K'),
    (N'1402', N'København K'),
    (N'1403', N'København K'),
    (N'1406', N'København K'),
    (N'1407', N'København K'),
    (N'1408', N'København K'),
    (N'1409', N'København K'),
    (N'1410', N'København K'),
    (N'1411', N'København K'),
    (N'1412', N'København K'),
    (N'1413', N'København K'),
    (N'1414', N'København K'),
    (N'1415', N'København K'),
    (N'1416', N'København K'),
    (N'1417', N'København K'),
    (N'1418', N'København K'),
    (N'1419', N'København K'),
    (N'1420', N'København K'),
    (N'1421', N'København K'),
    (N'1422', N'København K'),
    (N'1423', N'København K'),
    (N'1424', N'København K'),
    (N'1425', N'København K'),
    (N'1426', N'København K'),
    (N'1427', N'København K'),
    (N'1428', N'København K'),
    (N'1429', N'København K'),
    (N'1430', N'København K'),
    (N'1432', N'København K'),
    (N'1433', N'København K'),
    (N'1434', N'København K'),
    (N'1435', N'København K'),
    (N'1436', N'København K'),
    (N'1437', N'København K'),
    (N'1438', N'København K'),
    (N'1439', N'København K'),
    (N'1440', N'København K'),
    (N'1441', N'København K'),
    (N'1448', N'København K'),
    (N'1450', N'København K'),
    (N'1451', N'København K'),
    (N'1452', N'København K'),
    (N'1453', N'København K'),
    (N'1454', N'København K'),
    (N'1455', N'København K'),
    (N'1456', N'København K'),
    (N'1457', N'København K'),
    (N'1458', N'København K'),
    (N'1459', N'København K'),
    (N'1460', N'København K'),
    (N'1462', N'København K'),
    (N'1463', N'København K'),
    (N'1464', N'København K'),
    (N'1466', N'København K'),
    (N'1467', N'København K'),
    (N'1468', N'København K'),
    (N'1470', N'København K'),
    (N'1471', N'København K'),
    (N'1472', N'København K'),
    (N'1473', N'København K'),
    (N'1500', N'København V'),
    (N'1532', N'København V'),
    (N'1533', N'København V'),
    (N'1550', N'København V'),
    (N'1551', N'København V'),
    (N'1552', N'København V'),
    (N'1553', N'København V'),
    (N'1554', N'København V'),
    (N'1555', N'København V'),
    (N'1556', N'København V'),
    (N'1557', N'København V'),
    (N'1558', N'København V'),
    (N'1559', N'København V'),
    (N'1560', N'København V'),
    (N'1561', N'København V'),
    (N'1562', N'København V'),
    (N'1563', N'København V'),
    (N'1564', N'København V'),
    (N'1566', N'København V'),
    (N'1567', N'København V'),
    (N'1568', N'København V'),
    (N'1569', N'København V'),
    (N'1570', N'København V'),
    (N'1571', N'København V'),
    (N'1572', N'København V'),
    (N'1573', N'København V'),
    (N'1574', N'København V'),
    (N'1575', N'København V'),
    (N'1576', N'København V'),
    (N'1577', N'København V'),
    (N'1592', N'København V'),
    (N'1599', N'København V'),
    (N'1600', N'København V'),
    (N'1601', N'København V'),
    (N'1602', N'København V'),
    (N'1603', N'København V'),
    (N'1604', N'København V'),
    (N'1605', N'København V'),
    (N'1606', N'København V'),
    (N'1607', N'København V'),
    (N'1608', N'København V'),
    (N'1609', N'København V'),
    (N'1610', N'København V'),
    (N'1611', N'København V'),
    (N'1612', N'København V'),
    (N'1613', N'København V'),
    (N'1614', N'København V'),
    (N'1615', N'København V'),
    (N'1616', N'København V'),
    (N'1617', N'København V'),
    (N'1618', N'København V'),
    (N'1619', N'København V'),
    (N'1620', N'København V'),
    (N'1621', N'København V'),
    (N'1622', N'København V'),
    (N'1623', N'København V'),
    (N'1624', N'København V'),
    (N'1630', N'København V'),
    (N'1631', N'København V'),
    (N'1632', N'København V'),
    (N'1633', N'København V'),
    (N'1634', N'København V'),
    (N'1635', N'København V'),
    (N'1650', N'København V'),
    (N'1651', N'København V'),
    (N'1652', N'København V'),
    (N'1653', N'København V'),
    (N'1654', N'København V'),
    (N'1655', N'København V'),
    (N'1656', N'København V'),
    (N'1657', N'København V'),
    (N'1658', N'København V'),
    (N'1659', N'København V'),
    (N'1660', N'København V'),
    (N'1661', N'København V'),
    (N'1662', N'København V'),
    (N'1663', N'København V'),
    (N'1664', N'København V'),
    (N'1665', N'København V'),
    (N'1666', N'København V'),
    (N'1667', N'København V'),
    (N'1668', N'København V'),
    (N'1669', N'København V'),
    (N'1670', N'København V'),
    (N'1671', N'København V'),
    (N'1672', N'København V'),
    (N'1673', N'København V'),
    (N'1674', N'København V'),
    (N'1675', N'København V'),
    (N'1676', N'København V'),
    (N'1677', N'København V'),
    (N'1699', N'København V'),
    (N'1700', N'København V'),
    (N'1701', N'København V'),
    (N'1702', N'København V'),
    (N'1703', N'København V'),
    (N'1704', N'København V'),
    (N'1705', N'København V'),
    (N'1706', N'København V'),
    (N'1707', N'København V'),
    (N'1708', N'København V'),
    (N'1709', N'København V'),
    (N'1710', N'København V'),
    (N'1711', N'København V'),
    (N'1712', N'København V'),
    (N'1714', N'København V'),
    (N'1715', N'København V'),
    (N'1716', N'København V'),
    (N'1717', N'København V'),
    (N'1718', N'København V'),
    (N'1719', N'København V'),
    (N'1720', N'København V'),
    (N'1721', N'København V'),
    (N'1722', N'København V'),
    (N'1723', N'København V'),
    (N'1724', N'København V'),
    (N'1725', N'København V'),
    (N'1726', N'København V'),
    (N'1727', N'København V'),
    (N'1728', N'København V'),
    (N'1729', N'København V'),
    (N'1730', N'København V'),
    (N'1731', N'København V'),
    (N'1732', N'København V'),
    (N'1733', N'København V'),
    (N'1734', N'København V'),
    (N'1735', N'København V'),
    (N'1736', N'København V'),
    (N'1737', N'København V'),
    (N'1738', N'København V'),
    (N'1739', N'København V'),
    (N'1749', N'København V'),
    (N'1750', N'København V'),
    (N'1751', N'København V'),
    (N'1752', N'København V'),
    (N'1753', N'København V'),
    (N'1754', N'København V'),
    (N'1755', N'København V'),
    (N'1756', N'København V'),
    (N'1757', N'København V'),
    (N'1758', N'København V'),
    (N'1759', N'København V'),
    (N'1760', N'København V'),
    (N'1761', N'København V'),
    (N'1762', N'København V'),
    (N'1763', N'København V'),
    (N'1764', N'København V'),
    (N'1765', N'København V'),
    (N'1766', N'København V'),
    (N'1770', N'København V'),
    (N'1771', N'København V'),
    (N'1772', N'København V'),
    (N'1773', N'København V'),
    (N'1774', N'København V');

INSERT INTO dbo.PostalCode (PostalCode, City)
VALUES
    (N'1775', N'København V'),
    (N'1777', N'København V'),
    (N'1780', N'København V'),
    (N'1785', N'København V'),
    (N'1786', N'København V'),
    (N'1787', N'København V'),
    (N'1790', N'København V'),
    (N'1799', N'København V'),
    (N'1800', N'Frederiksberg C'),
    (N'1801', N'Frederiksberg C'),
    (N'1802', N'Frederiksberg C'),
    (N'1803', N'Frederiksberg C'),
    (N'1804', N'Frederiksberg C'),
    (N'1805', N'Frederiksberg C'),
    (N'1806', N'Frederiksberg C'),
    (N'1807', N'Frederiksberg C'),
    (N'1808', N'Frederiksberg C'),
    (N'1809', N'Frederiksberg C'),
    (N'1810', N'Frederiksberg C'),
    (N'1811', N'Frederiksberg C'),
    (N'1812', N'Frederiksberg C'),
    (N'1813', N'Frederiksberg C'),
    (N'1814', N'Frederiksberg C'),
    (N'1815', N'Frederiksberg C'),
    (N'1816', N'Frederiksberg C'),
    (N'1817', N'Frederiksberg C'),
    (N'1818', N'Frederiksberg C'),
    (N'1819', N'Frederiksberg C'),
    (N'1820', N'Frederiksberg C'),
    (N'1822', N'Frederiksberg C'),
    (N'1823', N'Frederiksberg C'),
    (N'1824', N'Frederiksberg C'),
    (N'1825', N'Frederiksberg C'),
    (N'1826', N'Frederiksberg C'),
    (N'1827', N'Frederiksberg C'),
    (N'1828', N'Frederiksberg C'),
    (N'1829', N'Frederiksberg C'),
    (N'1850', N'Frederiksberg C'),
    (N'1851', N'Frederiksberg C'),
    (N'1852', N'Frederiksberg C'),
    (N'1853', N'Frederiksberg C'),
    (N'1854', N'Frederiksberg C'),
    (N'1855', N'Frederiksberg C'),
    (N'1856', N'Frederiksberg C'),
    (N'1857', N'Frederiksberg C'),
    (N'1860', N'Frederiksberg C'),
    (N'1861', N'Frederiksberg C'),
    (N'1862', N'Frederiksberg C'),
    (N'1863', N'Frederiksberg C'),
    (N'1864', N'Frederiksberg C'),
    (N'1865', N'Frederiksberg C'),
    (N'1866', N'Frederiksberg C'),
    (N'1867', N'Frederiksberg C'),
    (N'1868', N'Frederiksberg C'),
    (N'1870', N'Frederiksberg C'),
    (N'1871', N'Frederiksberg C'),
    (N'1872', N'Frederiksberg C'),
    (N'1873', N'Frederiksberg C'),
    (N'1874', N'Frederiksberg C'),
    (N'1875', N'Frederiksberg C'),
    (N'1876', N'Frederiksberg C'),
    (N'1877', N'Frederiksberg C'),
    (N'1878', N'Frederiksberg C'),
    (N'1879', N'Frederiksberg C'),
    (N'1900', N'Frederiksberg C'),
    (N'1901', N'Frederiksberg C'),
    (N'1902', N'Frederiksberg C'),
    (N'1903', N'Frederiksberg C'),
    (N'1904', N'Frederiksberg C'),
    (N'1905', N'Frederiksberg C'),
    (N'1906', N'Frederiksberg C'),
    (N'1908', N'Frederiksberg C'),
    (N'1909', N'Frederiksberg C'),
    (N'1910', N'Frederiksberg C'),
    (N'1911', N'Frederiksberg C'),
    (N'1912', N'Frederiksberg C'),
    (N'1913', N'Frederiksberg C'),
    (N'1914', N'Frederiksberg C'),
    (N'1915', N'Frederiksberg C'),
    (N'1916', N'Frederiksberg C'),
    (N'1917', N'Frederiksberg C'),
    (N'1920', N'Frederiksberg C'),
    (N'1921', N'Frederiksberg C'),
    (N'1922', N'Frederiksberg C'),
    (N'1923', N'Frederiksberg C'),
    (N'1924', N'Frederiksberg C'),
    (N'1925', N'Frederiksberg C'),
    (N'1926', N'Frederiksberg C'),
    (N'1927', N'Frederiksberg C'),
    (N'1928', N'Frederiksberg C'),
    (N'1950', N'Frederiksberg C'),
    (N'1951', N'Frederiksberg C'),
    (N'1952', N'Frederiksberg C'),
    (N'1953', N'Frederiksberg C'),
    (N'1954', N'Frederiksberg C'),
    (N'1955', N'Frederiksberg C'),
    (N'1956', N'Frederiksberg C'),
    (N'1957', N'Frederiksberg C'),
    (N'1958', N'Frederiksberg C'),
    (N'1959', N'Frederiksberg C'),
    (N'1960', N'Frederiksberg C'),
    (N'1961', N'Frederiksberg C'),
    (N'1962', N'Frederiksberg C'),
    (N'1963', N'Frederiksberg C'),
    (N'1964', N'Frederiksberg C'),
    (N'1965', N'Frederiksberg C'),
    (N'1966', N'Frederiksberg C'),
    (N'1967', N'Frederiksberg C'),
    (N'1970', N'Frederiksberg C'),
    (N'1971', N'Frederiksberg C'),
    (N'1972', N'Frederiksberg C'),
    (N'1973', N'Frederiksberg C'),
    (N'1974', N'Frederiksberg C'),
    (N'2000', N'Frederiksberg'),
    (N'2100', N'København Ø'),
    (N'2150', N'Nordhavn'),
    (N'2200', N'København N'),
    (N'2300', N'København S'),
    (N'2400', N'København NV'),
    (N'2450', N'København SV'),
    (N'2500', N'Valby'),
    (N'2600', N'Glostrup'),
    (N'2605', N'Brøndby'),
    (N'2610', N'Rødovre'),
    (N'2620', N'Albertslund'),
    (N'2625', N'Vallensbæk'),
    (N'2630', N'Taastrup'),
    (N'2635', N'Ishøj'),
    (N'2640', N'Hedehusene'),
    (N'2650', N'Hvidovre'),
    (N'2660', N'Brøndby Strand'),
    (N'2665', N'Vallensbæk Strand'),
    (N'2670', N'Greve'),
    (N'2680', N'Solrød Strand'),
    (N'2690', N'Karlslunde'),
    (N'2700', N'Brønshøj'),
    (N'2720', N'Vanløse'),
    (N'2730', N'Herlev'),
    (N'2740', N'Skovlunde'),
    (N'2750', N'Ballerup'),
    (N'2760', N'Måløv'),
    (N'2765', N'Smørum'),
    (N'2770', N'Kastrup'),
    (N'2791', N'Dragør'),
    (N'2800', N'Kongens Lyngby'),
    (N'2820', N'Gentofte'),
    (N'2830', N'Virum'),
    (N'2840', N'Holte'),
    (N'2850', N'Nærum'),
    (N'2860', N'Søborg'),
    (N'2870', N'Dyssegård'),
    (N'2880', N'Bagsværd'),
    (N'2900', N'Hellerup'),
    (N'2920', N'Charlottenlund'),
    (N'2930', N'Klampenborg'),
    (N'2942', N'Skodsborg'),
    (N'2950', N'Vedbæk'),
    (N'2960', N'Rungsted Kyst'),
    (N'2970', N'Hørsholm'),
    (N'2980', N'Kokkedal'),
    (N'2990', N'Nivå'),
    (N'3000', N'Helsingør'),
    (N'3050', N'Humlebæk'),
    (N'3060', N'Espergærde'),
    (N'3070', N'Snekkersten'),
    (N'3080', N'Tikøb'),
    (N'3100', N'Hornbæk'),
    (N'3120', N'Dronningmølle'),
    (N'3140', N'Ålsgårde'),
    (N'3150', N'Hellebæk'),
    (N'3200', N'Helsinge'),
    (N'3210', N'Vejby'),
    (N'3220', N'Tisvildeleje'),
    (N'3230', N'Græsted'),
    (N'3250', N'Gilleleje'),
    (N'3300', N'Frederiksværk'),
    (N'3310', N'Ølsted'),
    (N'3320', N'Skævinge'),
    (N'3330', N'Gørløse'),
    (N'3360', N'Liseleje'),
    (N'3370', N'Melby'),
    (N'3390', N'Hundested'),
    (N'3400', N'Hillerød'),
    (N'3450', N'Allerød'),
    (N'3460', N'Birkerød'),
    (N'3480', N'Fredensborg'),
    (N'3490', N'Kvistgård'),
    (N'3500', N'Værløse'),
    (N'3520', N'Farum'),
    (N'3540', N'Lynge'),
    (N'3550', N'Slangerup'),
    (N'3600', N'Frederikssund'),
    (N'3630', N'Jægerspris'),
    (N'3650', N'Ølstykke'),
    (N'3660', N'Stenløse'),
    (N'3670', N'Veksø Sjælland'),
    (N'3700', N'Rønne'),
    (N'3720', N'Aakirkeby'),
    (N'3730', N'Nexø'),
    (N'3740', N'Svaneke'),
    (N'3751', N'Østermarie'),
    (N'3760', N'Gudhjem'),
    (N'3770', N'Allinge'),
    (N'3782', N'Klemensker'),
    (N'3790', N'Hasle'),
    (N'4000', N'Roskilde'),
    (N'4030', N'Tune'),
    (N'4040', N'Jyllinge'),
    (N'4050', N'Skibby'),
    (N'4060', N'Kirke Såby'),
    (N'4070', N'Kirke Hyllinge'),
    (N'4100', N'Ringsted'),
    (N'4130', N'Viby Sjælland'),
    (N'4140', N'Borup'),
    (N'4160', N'Herlufmagle'),
    (N'4171', N'Glumsø'),
    (N'4173', N'Fjenneslev'),
    (N'4174', N'Jystrup Midtsj'),
    (N'4180', N'Sorø'),
    (N'4190', N'Munke Bjergby'),
    (N'4200', N'Slagelse'),
    (N'4220', N'Korsør'),
    (N'4230', N'Skælskør'),
    (N'4241', N'Vemmelev'),
    (N'4242', N'Boeslunde'),
    (N'4243', N'Rude'),
    (N'4244', N'Agersø'),
    (N'4245', N'Omø'),
    (N'4250', N'Fuglebjerg'),
    (N'4261', N'Dalmose'),
    (N'4262', N'Sandved'),
    (N'4270', N'Høng'),
    (N'4281', N'Gørlev'),
    (N'4291', N'Ruds Vedby'),
    (N'4293', N'Dianalund'),
    (N'4295', N'Stenlille'),
    (N'4296', N'Nyrup'),
    (N'4300', N'Holbæk'),
    (N'4305', N'Orø'),
    (N'4320', N'Lejre'),
    (N'4330', N'Hvalsø'),
    (N'4340', N'Tølløse'),
    (N'4350', N'Ugerløse'),
    (N'4360', N'Kirke Eskilstrup'),
    (N'4370', N'Store Merløse'),
    (N'4390', N'Vipperød'),
    (N'4400', N'Kalundborg'),
    (N'4420', N'Regstrup'),
    (N'4440', N'Mørkøv'),
    (N'4450', N'Jyderup'),
    (N'4460', N'Snertinge'),
    (N'4470', N'Svebølle'),
    (N'4480', N'Store Fuglede'),
    (N'4490', N'Jerslev Sjælland'),
    (N'4500', N'Nykøbing Sj'),
    (N'4520', N'Svinninge'),
    (N'4532', N'Gislinge'),
    (N'4534', N'Hørve'),
    (N'4540', N'Fårevejle'),
    (N'4550', N'Asnæs'),
    (N'4560', N'Vig'),
    (N'4571', N'Grevinge'),
    (N'4572', N'Nørre Asmindrup'),
    (N'4573', N'Højby'),
    (N'4581', N'Rørvig'),
    (N'4583', N'Sjællands Odde'),
    (N'4591', N'Føllenslev'),
    (N'4592', N'Sejerø'),
    (N'4593', N'Eskebjerg'),
    (N'4600', N'Køge'),
    (N'4621', N'Gadstrup'),
    (N'4622', N'Havdrup'),
    (N'4623', N'Lille Skensved'),
    (N'4632', N'Bjæverskov'),
    (N'4640', N'Faxe'),
    (N'4652', N'Hårlev'),
    (N'4653', N'Karise'),
    (N'4654', N'Faxe Ladeplads'),
    (N'4660', N'Store Heddinge'),
    (N'4671', N'Strøby'),
    (N'4672', N'Klippinge'),
    (N'4673', N'Rødvig Stevns'),
    (N'4681', N'Herfølge'),
    (N'4682', N'Tureby'),
    (N'4683', N'Rønnede'),
    (N'4684', N'Holmegaard'),
    (N'4690', N'Haslev'),
    (N'4700', N'Næstved'),
    (N'4720', N'Præstø'),
    (N'4733', N'Tappernøje'),
    (N'4735', N'Mern'),
    (N'4736', N'Karrebæksminde'),
    (N'4750', N'Lundby'),
    (N'4760', N'Vordingborg'),
    (N'4771', N'Kalvehave'),
    (N'4772', N'Langebæk'),
    (N'4773', N'Stensved'),
    (N'4780', N'Stege'),
    (N'4791', N'Borre'),
    (N'4792', N'Askeby'),
    (N'4793', N'Bogø By'),
    (N'4800', N'Nykøbing F'),
    (N'4840', N'Nørre Alslev'),
    (N'4850', N'Stubbekøbing'),
    (N'4862', N'Guldborg'),
    (N'4863', N'Eskilstrup'),
    (N'4871', N'Horbelev'),
    (N'4872', N'Idestrup'),
    (N'4873', N'Væggerløse'),
    (N'4874', N'Gedser'),
    (N'4880', N'Nysted'),
    (N'4891', N'Toreby L'),
    (N'4892', N'Kettinge'),
    (N'4894', N'Øster Ulslev'),
    (N'4895', N'Errindlev'),
    (N'4900', N'Nakskov'),
    (N'4912', N'Harpelunde'),
    (N'4913', N'Horslunde'),
    (N'4920', N'Søllested'),
    (N'4930', N'Maribo'),
    (N'4941', N'Bandholm'),
    (N'4942', N'Askø'),
    (N'4943', N'Torrig L'),
    (N'4944', N'Fejø'),
    (N'4945', N'Femø'),
    (N'4951', N'Nørreballe'),
    (N'4952', N'Stokkemarke'),
    (N'4953', N'Vesterborg'),
    (N'4960', N'Holeby'),
    (N'4970', N'Rødby'),
    (N'4983', N'Dannemare'),
    (N'4990', N'Sakskøbing'),
    (N'5000', N'Odense C'),
    (N'5200', N'Odense V'),
    (N'5210', N'Odense NV'),
    (N'5220', N'Odense SØ'),
    (N'5230', N'Odense M'),
    (N'5240', N'Odense NØ'),
    (N'5250', N'Odense SV'),
    (N'5260', N'Odense S'),
    (N'5270', N'Odense N'),
    (N'5290', N'Marslev'),
    (N'5300', N'Kerteminde'),
    (N'5320', N'Agedrup'),
    (N'5330', N'Munkebo'),
    (N'5350', N'Rynkeby'),
    (N'5370', N'Mesinge'),
    (N'5380', N'Dalby'),
    (N'5390', N'Martofte'),
    (N'5400', N'Bogense'),
    (N'5450', N'Otterup'),
    (N'5462', N'Morud'),
    (N'5463', N'Harndrup'),
    (N'5464', N'Brenderup Fyn'),
    (N'5466', N'Asperup'),
    (N'5471', N'Søndersø'),
    (N'5474', N'Veflinge'),
    (N'5485', N'Skamby'),
    (N'5491', N'Blommenslyst'),
    (N'5492', N'Vissenbjerg'),
    (N'5500', N'Middelfart'),
    (N'5540', N'Ullerslev'),
    (N'5550', N'Langeskov'),
    (N'5560', N'Aarup'),
    (N'5580', N'Nørre Aaby'),
    (N'5591', N'Gelsted'),
    (N'5592', N'Ejby'),
    (N'5600', N'Faaborg'),
    (N'5601', N'Lyø'),
    (N'5602', N'Avernakø'),
    (N'5603', N'Bjørnø'),
    (N'5610', N'Assens'),
    (N'5620', N'Glamsbjerg'),
    (N'5631', N'Ebberup'),
    (N'5642', N'Millinge'),
    (N'5672', N'Broby'),
    (N'5683', N'Haarby'),
    (N'5690', N'Tommerup'),
    (N'5700', N'Svendborg'),
    (N'5750', N'Ringe'),
    (N'5762', N'Vester Skerninge'),
    (N'5771', N'Stenstrup'),
    (N'5772', N'Kværndrup'),
    (N'5792', N'Årslev'),
    (N'5800', N'Nyborg'),
    (N'5853', N'Ørbæk'),
    (N'5854', N'Gislev'),
    (N'5856', N'Ryslinge'),
    (N'5863', N'Ferritslev Fyn'),
    (N'5871', N'Frørup'),
    (N'5874', N'Hesselager'),
    (N'5881', N'Skårup Fyn'),
    (N'5882', N'Vejstrup'),
    (N'5883', N'Oure'),
    (N'5884', N'Gudme'),
    (N'5892', N'Gudbjerg Sydfyn'),
    (N'5900', N'Rudkøbing'),
    (N'5932', N'Humble'),
    (N'5935', N'Bagenkop'),
    (N'5943', N'Strynø');

INSERT INTO dbo.PostalCode (PostalCode, City)
VALUES
    (N'5953', N'Tranekær'),
    (N'5960', N'Marstal'),
    (N'5965', N'Birkholm'),
    (N'5970', N'Ærøskøbing'),
    (N'5985', N'Søby Ærø'),
    (N'6000', N'Kolding'),
    (N'6040', N'Egtved'),
    (N'6051', N'Almind'),
    (N'6052', N'Viuf'),
    (N'6064', N'Jordrup'),
    (N'6070', N'Christiansfeld'),
    (N'6091', N'Bjert'),
    (N'6092', N'Sønder Stenderup'),
    (N'6093', N'Sjølund'),
    (N'6094', N'Hejls'),
    (N'6100', N'Haderslev'),
    (N'6200', N'Aabenraa'),
    (N'6210', N'Barsø'),
    (N'6230', N'Rødekro'),
    (N'6240', N'Løgumkloster'),
    (N'6261', N'Bredebro'),
    (N'6270', N'Tønder'),
    (N'6280', N'Højer'),
    (N'6300', N'Gråsten'),
    (N'6310', N'Broager'),
    (N'6320', N'Egernsund'),
    (N'6330', N'Padborg'),
    (N'6340', N'Kruså'),
    (N'6360', N'Tinglev'),
    (N'6372', N'Bylderup-Bov'),
    (N'6392', N'Bolderslev'),
    (N'6400', N'Sønderborg'),
    (N'6430', N'Nordborg'),
    (N'6440', N'Augustenborg'),
    (N'6470', N'Sydals'),
    (N'6500', N'Vojens'),
    (N'6510', N'Gram'),
    (N'6520', N'Toftlund'),
    (N'6534', N'Agerskov'),
    (N'6535', N'Branderup J'),
    (N'6541', N'Bevtoft'),
    (N'6560', N'Sommersted'),
    (N'6580', N'Vamdrup'),
    (N'6600', N'Vejen'),
    (N'6621', N'Gesten'),
    (N'6622', N'Bække'),
    (N'6623', N'Vorbasse'),
    (N'6630', N'Rødding'),
    (N'6640', N'Lunderskov'),
    (N'6650', N'Brørup'),
    (N'6660', N'Lintrup'),
    (N'6670', N'Holsted'),
    (N'6682', N'Hovborg'),
    (N'6683', N'Føvling'),
    (N'6690', N'Gørding'),
    (N'6700', N'Esbjerg'),
    (N'6705', N'Esbjerg Ø'),
    (N'6710', N'Esbjerg V'),
    (N'6715', N'Esbjerg N'),
    (N'6720', N'Fanø'),
    (N'6731', N'Tjæreborg'),
    (N'6740', N'Bramming'),
    (N'6752', N'Glejbjerg'),
    (N'6753', N'Agerbæk'),
    (N'6760', N'Ribe'),
    (N'6771', N'Gredstedbro'),
    (N'6780', N'Skærbæk'),
    (N'6792', N'Rømø'),
    (N'6800', N'Varde'),
    (N'6818', N'Årre'),
    (N'6823', N'Ansager'),
    (N'6830', N'Nørre Nebel'),
    (N'6840', N'Oksbøl'),
    (N'6851', N'Janderup Vestj'),
    (N'6852', N'Billum'),
    (N'6853', N'Vejers Strand'),
    (N'6854', N'Henne'),
    (N'6855', N'Outrup'),
    (N'6857', N'Blåvand'),
    (N'6862', N'Tistrup'),
    (N'6870', N'Ølgod'),
    (N'6880', N'Tarm'),
    (N'6893', N'Hemmet'),
    (N'6900', N'Skjern'),
    (N'6920', N'Videbæk'),
    (N'6933', N'Kibæk'),
    (N'6940', N'Lem St'),
    (N'6950', N'Ringkøbing'),
    (N'6960', N'Hvide Sande'),
    (N'6971', N'Spjald'),
    (N'6973', N'Ørnhøj'),
    (N'6980', N'Tim'),
    (N'6990', N'Ulfborg'),
    (N'7000', N'Fredericia'),
    (N'7007', N'Fredericia'),
    (N'7080', N'Børkop'),
    (N'7100', N'Vejle'),
    (N'7120', N'Vejle Øst'),
    (N'7130', N'Juelsminde'),
    (N'7140', N'Stouby'),
    (N'7150', N'Barrit'),
    (N'7160', N'Tørring'),
    (N'7171', N'Uldum'),
    (N'7173', N'Vonge'),
    (N'7182', N'Bredsten'),
    (N'7183', N'Randbøl'),
    (N'7184', N'Vandel'),
    (N'7190', N'Billund'),
    (N'7200', N'Grindsted'),
    (N'7250', N'Hejnsvig'),
    (N'7260', N'Sønder Omme'),
    (N'7270', N'Stakroge'),
    (N'7280', N'Sønder Felding'),
    (N'7300', N'Jelling'),
    (N'7321', N'Gadbjerg'),
    (N'7323', N'Give'),
    (N'7330', N'Brande'),
    (N'7361', N'Ejstrupholm'),
    (N'7362', N'Hampen'),
    (N'7400', N'Herning'),
    (N'7430', N'Ikast'),
    (N'7441', N'Bording'),
    (N'7442', N'Engesvang'),
    (N'7451', N'Sunds'),
    (N'7470', N'Karup J'),
    (N'7480', N'Vildbjerg'),
    (N'7490', N'Aulum'),
    (N'7500', N'Holstebro'),
    (N'7540', N'Haderup'),
    (N'7550', N'Sørvad'),
    (N'7560', N'Hjerm'),
    (N'7570', N'Vemb'),
    (N'7600', N'Struer'),
    (N'7620', N'Lemvig'),
    (N'7650', N'Bøvlingbjerg'),
    (N'7660', N'Bækmarksbro'),
    (N'7673', N'Harboøre'),
    (N'7680', N'Thyborøn'),
    (N'7700', N'Thisted'),
    (N'7730', N'Hanstholm'),
    (N'7741', N'Frøstrup'),
    (N'7742', N'Vesløs'),
    (N'7752', N'Snedsted'),
    (N'7755', N'Bedsted Thy'),
    (N'7760', N'Hurup Thy'),
    (N'7770', N'Vestervig'),
    (N'7790', N'Thyholm'),
    (N'7800', N'Skive'),
    (N'7830', N'Vinderup'),
    (N'7840', N'Højslev'),
    (N'7850', N'Stoholm Jyll'),
    (N'7860', N'Spøttrup'),
    (N'7870', N'Roslev'),
    (N'7884', N'Fur'),
    (N'7900', N'Nykøbing M'),
    (N'7950', N'Erslev'),
    (N'7960', N'Karby'),
    (N'7970', N'Redsted M'),
    (N'7980', N'Vils'),
    (N'7990', N'Øster Assels'),
    (N'8000', N'Aarhus C'),
    (N'8200', N'Aarhus N'),
    (N'8210', N'Aarhus V'),
    (N'8220', N'Brabrand'),
    (N'8230', N'Åbyhøj'),
    (N'8240', N'Risskov'),
    (N'8245', N'Risskov Ø'),
    (N'8250', N'Egå'),
    (N'8260', N'Viby J'),
    (N'8270', N'Højbjerg'),
    (N'8300', N'Odder'),
    (N'8305', N'Samsø'),
    (N'8310', N'Tranbjerg J'),
    (N'8320', N'Mårslet'),
    (N'8330', N'Beder'),
    (N'8340', N'Malling'),
    (N'8350', N'Hundslund'),
    (N'8355', N'Solbjerg'),
    (N'8361', N'Hasselager'),
    (N'8362', N'Hørning'),
    (N'8370', N'Hadsten'),
    (N'8380', N'Trige'),
    (N'8381', N'Tilst'),
    (N'8382', N'Hinnerup'),
    (N'8400', N'Ebeltoft'),
    (N'8410', N'Rønde'),
    (N'8420', N'Knebel'),
    (N'8444', N'Balle'),
    (N'8450', N'Hammel'),
    (N'8462', N'Harlev J'),
    (N'8464', N'Galten'),
    (N'8471', N'Sabro'),
    (N'8472', N'Sporup'),
    (N'8500', N'Grenaa'),
    (N'8520', N'Lystrup'),
    (N'8530', N'Hjortshøj'),
    (N'8541', N'Skødstrup'),
    (N'8543', N'Hornslet'),
    (N'8544', N'Mørke'),
    (N'8550', N'Ryomgård'),
    (N'8560', N'Kolind'),
    (N'8570', N'Trustrup'),
    (N'8581', N'Nimtofte'),
    (N'8585', N'Glesborg'),
    (N'8586', N'Ørum Djurs'),
    (N'8592', N'Anholt'),
    (N'8600', N'Silkeborg'),
    (N'8620', N'Kjellerup'),
    (N'8632', N'Lemming'),
    (N'8641', N'Sorring'),
    (N'8643', N'Ans By'),
    (N'8653', N'Them'),
    (N'8654', N'Bryrup'),
    (N'8660', N'Skanderborg'),
    (N'8670', N'Låsby'),
    (N'8680', N'Ry'),
    (N'8700', N'Horsens'),
    (N'8721', N'Daugård'),
    (N'8722', N'Hedensted'),
    (N'8723', N'Løsning'),
    (N'8732', N'Hovedgård'),
    (N'8740', N'Brædstrup'),
    (N'8751', N'Gedved'),
    (N'8752', N'Østbirk'),
    (N'8762', N'Flemming'),
    (N'8763', N'Rask Mølle'),
    (N'8765', N'Klovborg'),
    (N'8766', N'Nørre Snede'),
    (N'8781', N'Stenderup'),
    (N'8783', N'Hornsyld'),
    (N'8789', N'Endelave'),
    (N'8799', N'Tunø'),
    (N'8800', N'Viborg'),
    (N'8830', N'Tjele'),
    (N'8831', N'Løgstrup'),
    (N'8832', N'Skals'),
    (N'8840', N'Rødkærsbro'),
    (N'8850', N'Bjerringbro'),
    (N'8860', N'Ulstrup'),
    (N'8870', N'Langå'),
    (N'8881', N'Thorsø'),
    (N'8882', N'Fårvang'),
    (N'8883', N'Gjern'),
    (N'8900', N'Randers C'),
    (N'8920', N'Randers NV'),
    (N'8930', N'Randers NØ'),
    (N'8940', N'Randers SV'),
    (N'8950', N'Ørsted'),
    (N'8960', N'Randers SØ'),
    (N'8961', N'Allingåbro'),
    (N'8963', N'Auning'),
    (N'8970', N'Havndal'),
    (N'8981', N'Spentrup'),
    (N'8983', N'Gjerlev J'),
    (N'8990', N'Fårup'),
    (N'9000', N'Aalborg'),
    (N'9200', N'Aalborg SV'),
    (N'9210', N'Aalborg SØ'),
    (N'9220', N'Aalborg Øst'),
    (N'9230', N'Svenstrup J'),
    (N'9240', N'Nibe'),
    (N'9260', N'Gistrup'),
    (N'9270', N'Klarup'),
    (N'9280', N'Storvorde'),
    (N'9293', N'Kongerslev'),
    (N'9300', N'Sæby'),
    (N'9310', N'Vodskov'),
    (N'9320', N'Hjallerup'),
    (N'9330', N'Dronninglund'),
    (N'9340', N'Asaa'),
    (N'9352', N'Dybvad'),
    (N'9362', N'Gandrup'),
    (N'9370', N'Hals'),
    (N'9380', N'Vestbjerg'),
    (N'9381', N'Sulsted'),
    (N'9382', N'Tylstrup'),
    (N'9400', N'Nørresundby'),
    (N'9430', N'Vadum'),
    (N'9440', N'Aabybro'),
    (N'9460', N'Brovst'),
    (N'9480', N'Løkken'),
    (N'9490', N'Pandrup'),
    (N'9492', N'Blokhus'),
    (N'9493', N'Saltum'),
    (N'9500', N'Hobro'),
    (N'9510', N'Arden'),
    (N'9520', N'Skørping'),
    (N'9530', N'Støvring'),
    (N'9541', N'Suldrup'),
    (N'9550', N'Mariager'),
    (N'9560', N'Hadsund'),
    (N'9574', N'Bælum'),
    (N'9575', N'Terndrup'),
    (N'9600', N'Aars'),
    (N'9610', N'Nørager'),
    (N'9620', N'Aalestrup'),
    (N'9631', N'Gedsted'),
    (N'9632', N'Møldrup'),
    (N'9640', N'Farsø'),
    (N'9670', N'Løgstør'),
    (N'9681', N'Ranum'),
    (N'9690', N'Fjerritslev'),
    (N'9700', N'Brønderslev'),
    (N'9740', N'Jerslev J'),
    (N'9750', N'Østervrå'),
    (N'9760', N'Vrå'),
    (N'9800', N'Hjørring'),
    (N'9830', N'Tårs'),
    (N'9850', N'Hirtshals'),
    (N'9870', N'Sindal'),
    (N'9881', N'Bindslev'),
    (N'9900', N'Frederikshavn'),
    (N'9940', N'Læsø'),
    (N'9970', N'Strandby'),
    (N'9981', N'Jerup'),
    (N'9982', N'Ålbæk'),
    (N'9990', N'Skagen');
GO

-- Kunde: navn (paakraevet), adresse og postnummer
CREATE TABLE dbo.Customer (
        CustomerId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Customer PRIMARY KEY,
        Name       NVARCHAR(100) NOT NULL,
        Address    NVARCHAR(100) NULL,
        PostalCode NVARCHAR(4)  NULL CONSTRAINT FK_Customer_PostalCode REFERENCES dbo.PostalCode(PostalCode)
    );
GO

-- Kontaktperson: navn (paakraevet), telefon og e-mail
CREATE TABLE dbo.ContactPerson (
        ContactPersonId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_ContactPerson PRIMARY KEY,
        CustomerId      INT NOT NULL CONSTRAINT FK_ContactPerson_Customer REFERENCES dbo.Customer(CustomerId),
        Name            NVARCHAR(100) NOT NULL,
        Phone           NVARCHAR(20)  NULL,
        Email           NVARCHAR(100) NULL
    );
GO

-- Opgave: hoerer til én kunde
CREATE TABLE dbo.Assignment (
        AssignmentId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Assignment PRIMARY KEY,
        CustomerId   INT NOT NULL CONSTRAINT FK_Assignment_Customer REFERENCES dbo.Customer(CustomerId),
        Title        NVARCHAR(120)  NOT NULL,
        Description  NVARCHAR(1000) NULL,
        IsActive     BIT NOT NULL CONSTRAINT DF_Assignment_IsActive DEFAULT 1
    );
GO

-- Aftale: præcis én pr. opgave (UNIQUE paa AssignmentId goer forholdet 1-1)
CREATE TABLE dbo.Agreement (
        AgreementId           INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Agreement PRIMARY KEY,
        AssignmentId          INT NOT NULL
            CONSTRAINT FK_Agreement_Assignment REFERENCES dbo.Assignment(AssignmentId)
            CONSTRAINT UQ_Agreement_AssignmentId UNIQUE,
        ValidFrom             DATE          NOT NULL,
        ValidTo               DATE          NULL,
        HourlyRate            DECIMAL(18,2) NOT NULL,
        TransportBillable     BIT           NOT NULL,
        TransportHourlyRate   DECIMAL(18,2) NULL,
        ReportingFrequency    NVARCHAR(20)  NOT NULL,
        AgreementDocumentPath NVARCHAR(500) NULL,
        CONSTRAINT CK_Agreement_Dates CHECK (ValidTo IS NULL OR ValidTo >= ValidFrom),
        CONSTRAINT CK_Agreement_HourlyRate CHECK (HourlyRate >= 0),
        CONSTRAINT CK_Agreement_TransportRate CHECK (
            (TransportBillable = 0 AND TransportHourlyRate IS NULL)
            OR (TransportBillable = 1 AND TransportHourlyRate IS NOT NULL AND TransportHourlyRate >= 0)),
        CONSTRAINT CK_Agreement_Frequency CHECK (ReportingFrequency IN (N'Weekly', N'Biweekly', N'Monthly'))
    );
GO

-- Opgavenote: hoerer til præcis én opgave
CREATE TABLE dbo.AssignmentNote (
        NoteId       INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_AssignmentNote PRIMARY KEY,
        AssignmentId INT NOT NULL
            CONSTRAINT FK_AssignmentNote_Assignment REFERENCES dbo.Assignment(AssignmentId),
        NoteDate     DATE NOT NULL
            CONSTRAINT DF_AssignmentNote_NoteDate DEFAULT SYSDATETIME(),
        NoteText     NVARCHAR(MAX) NOT NULL
    );
GO

-- ------------------------------------------------------------
-- PROCEDURER: KUNDE
-- ------------------------------------------------------------

CREATE PROCEDURE app.usp_Customer_Create
    @Name       NVARCHAR(100),
    @Address    NVARCHAR(100) = NULL,
    @PostalCode NVARCHAR(10)  = NULL,
    @City       NVARCHAR(50)  = NULL,
    @CustomerId INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        IF @Name IS NULL OR @Name = N''
            THROW 50001, N'Kundenavn skal udfyldes.', 1;

        BEGIN TRANSACTION;

        IF @PostalCode IS NOT NULL
        BEGIN
            IF NOT EXISTS (SELECT 1 FROM dbo.PostalCode WHERE PostalCode = @PostalCode)
            BEGIN
                -- Nyt postnummer kraever, at byen er angivet (UC-A1, extension 3c)
                IF @City IS NULL
                    THROW 50002, N'Byen skal angives for et nyt postnummer.', 1;

                INSERT INTO dbo.PostalCode (PostalCode, City) VALUES (@PostalCode, @City);
            END
            ELSE IF @City IS NOT NULL
                AND NOT EXISTS (SELECT 1 FROM dbo.PostalCode WHERE PostalCode = @PostalCode AND City = @City)
                -- Postnummeret findes allerede med en anden by
                THROW 50010, N'Postnummeret hører til en anden by. Ret byen, eller lad den stå tom.', 1;
        END;

        INSERT INTO dbo.Customer (Name, Address, PostalCode)
        VALUES (@Name, @Address, @PostalCode);

        SET @CustomerId = SCOPE_IDENTITY();

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

CREATE PROCEDURE app.usp_Customer_Update
    @CustomerId INT,
    @Name       NVARCHAR(100),
    @Address    NVARCHAR(100) = NULL,
    @PostalCode NVARCHAR(10)  = NULL,
    @City       NVARCHAR(50)  = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        IF @Name IS NULL OR @Name = N''
            THROW 50001, N'Kundenavn skal udfyldes.', 1;

        BEGIN TRANSACTION;

        IF @PostalCode IS NOT NULL
        BEGIN
            IF NOT EXISTS (SELECT 1 FROM dbo.PostalCode WHERE PostalCode = @PostalCode)
            BEGIN
                -- Nyt postnummer kraever, at byen er angivet (UC-A1, extension 3c)
                IF @City IS NULL
                    THROW 50002, N'Byen skal angives for et nyt postnummer.', 1;

                INSERT INTO dbo.PostalCode (PostalCode, City) VALUES (@PostalCode, @City);
            END
            ELSE IF @City IS NOT NULL
                AND NOT EXISTS (SELECT 1 FROM dbo.PostalCode WHERE PostalCode = @PostalCode AND City = @City)
                -- Postnummeret findes allerede med en anden by
                THROW 50010, N'Postnummeret hører til en anden by. Ret byen, eller lad den stå tom.', 1;
        END;

        UPDATE dbo.Customer
        SET Name       = @Name,
            Address    = @Address,
            PostalCode = @PostalCode
        WHERE CustomerId = @CustomerId;

        IF @@ROWCOUNT = 0
            THROW 50007, N'Kunden blev ikke fundet.', 1;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

CREATE PROCEDURE app.usp_Customer_GetAll
AS
BEGIN
    SET NOCOUNT ON;
    SELECT c.CustomerId, c.Name, c.Address, c.PostalCode, p.City
    FROM dbo.Customer AS c
    LEFT JOIN dbo.PostalCode AS p ON p.PostalCode = c.PostalCode
    ORDER BY c.Name;
END;
GO

-- Opslag: hvilken by hoerer til et postnummer (bruges til at udfylde byen automatisk)
CREATE PROCEDURE app.usp_PostalCode_GetCity
    @PostalCode NVARCHAR(4)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT City
    FROM dbo.PostalCode
    WHERE PostalCode = @PostalCode;
END;
GO

-- ------------------------------------------------------------
-- PROCEDURER: KONTAKTPERSON
-- ------------------------------------------------------------

CREATE PROCEDURE app.usp_ContactPerson_GetByCustomer
    @CustomerId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT ContactPersonId, CustomerId, Name, Phone, Email
    FROM dbo.ContactPerson
    WHERE CustomerId = @CustomerId
    ORDER BY ContactPersonId DESC;
END;
GO

CREATE PROCEDURE app.usp_ContactPerson_Create
    @CustomerId      INT,
    @Name            NVARCHAR(100),
    @Phone           NVARCHAR(20)  = NULL,
    @Email           NVARCHAR(100) = NULL,
    @ContactPersonId INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF (@Name IS NULL OR @Name = N'')
        THROW 50003, N'Kontaktpersonens navn skal udfyldes.', 1;

    INSERT INTO dbo.ContactPerson (CustomerId, Name, Phone, Email)
    VALUES (
        @CustomerId,
        @Name,
        @Phone,
        @Email
    );

    SET @ContactPersonId = SCOPE_IDENTITY();
END;
GO

CREATE PROCEDURE app.usp_ContactPerson_Update
    @ContactPersonId INT,
    @CustomerId      INT,
    @Name            NVARCHAR(100),
    @Phone           NVARCHAR(20)  = NULL,
    @Email           NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF (@Name IS NULL OR @Name = N'')
        THROW 50003, N'Kontaktpersonens navn skal udfyldes.', 1;

    UPDATE dbo.ContactPerson
    SET Name  = @Name,
        Phone = @Phone,
        Email = @Email
    WHERE ContactPersonId = @ContactPersonId
      AND CustomerId      = @CustomerId;

    IF @@ROWCOUNT = 0
        THROW 50005, N'Kontaktpersonen blev ikke fundet.', 1;
END;
GO

-- ------------------------------------------------------------
-- PROCEDURER: SLETNING (kunde, kontaktperson, opgave)
-- Kunde kan kun slettes uden opgaver. Opgave kan kun slettes, før aftalen er startet.
-- Fejlnumre: 50020 (kunde har opgaver) og 50021 (opgavens aftale er startet). 50013-50019 bruges af Epic B.
-- ------------------------------------------------------------

-- Sletter en kunde uden opgaver (og kundens kontaktpersoner)
CREATE PROCEDURE app.usp_Customer_Delete
    @CustomerId INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        IF NOT EXISTS (SELECT 1 FROM dbo.Customer WHERE CustomerId = @CustomerId)
            THROW 50007, N'Kunden blev ikke fundet.', 1;

        -- En kunde med opgaver kan ikke slettes: opgaverne bærer aftaler og (senere) registreret tid
        IF EXISTS (SELECT 1 FROM dbo.Assignment WHERE CustomerId = @CustomerId)
            THROW 50020, N'Kunden har opgaver og kan ikke slettes.', 1;

        DELETE FROM dbo.ContactPerson WHERE CustomerId = @CustomerId;
        DELETE FROM dbo.Customer      WHERE CustomerId = @CustomerId;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

-- Sletter en kontaktperson
CREATE PROCEDURE app.usp_ContactPerson_Delete
    @ContactPersonId INT,
    @CustomerId      INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DELETE FROM dbo.ContactPerson
    WHERE ContactPersonId = @ContactPersonId
      AND CustomerId      = @CustomerId;

    IF @@ROWCOUNT = 0
        THROW 50005, N'Kontaktpersonen blev ikke fundet.', 1;
END;
GO

-- Sletter en opgave, hvis aftalen ikke er startet (aftale og noter slettes med)
CREATE PROCEDURE app.usp_Assignment_Delete
    @AssignmentId INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        IF NOT EXISTS (SELECT 1 FROM dbo.Assignment WHERE AssignmentId = @AssignmentId)
            THROW 50008, N'Opgaven blev ikke fundet.', 1;

        -- Er aftalen startet (eller findes der registreret tid), bærer den prisen for tid. Så kan opgaven ikke slettes
        IF EXISTS (SELECT 1 FROM dbo.Agreement
                   WHERE AssignmentId = @AssignmentId
                     AND ValidFrom <= SYSDATETIME())
           OR EXISTS (SELECT 1 FROM dbo.TimeRegistration WHERE AssignmentId = @AssignmentId)
            THROW 50021, N'Opgavens aftale er startet, og opgaven kan ikke slettes.', 1;

        -- Planlagte kalenderbegivenheder (Epic B) slettes sammen med opgaven
        DELETE FROM dbo.CalendarEvent  WHERE AssignmentId = @AssignmentId;
        DELETE FROM dbo.AssignmentNote WHERE AssignmentId = @AssignmentId;
        DELETE FROM dbo.Agreement      WHERE AssignmentId = @AssignmentId;
        DELETE FROM dbo.Assignment     WHERE AssignmentId = @AssignmentId;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

-- ------------------------------------------------------------
-- PROCEDURER: OPGAVE OG AFTALE
-- ------------------------------------------------------------

-- Opgaver for én kunde, med aftalens datoer og priser (til kundesiden)
CREATE PROCEDURE app.usp_Assignment_GetByCustomer
    @CustomerId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT a.AssignmentId, a.CustomerId, a.Title, a.Description, a.IsActive,
           g.ValidFrom, g.ValidTo, g.HourlyRate,
           g.TransportBillable, g.TransportHourlyRate, g.ReportingFrequency,
           g.AgreementDocumentPath
    FROM dbo.Assignment AS a
    LEFT JOIN dbo.Agreement AS g ON g.AssignmentId = a.AssignmentId
    WHERE a.CustomerId = @CustomerId
    ORDER BY a.AssignmentId DESC;
END;
GO

-- Alle opgaver med aftale paa tvaers af kunder (til siden Kontrakter)
CREATE PROCEDURE app.usp_Assignment_GetAll
AS
BEGIN
    SET NOCOUNT ON;
    SELECT a.AssignmentId, a.CustomerId, c.Name, a.Title, a.IsActive,
           g.ValidFrom, g.ValidTo, g.HourlyRate,
           g.TransportBillable, g.TransportHourlyRate, g.ReportingFrequency
    FROM dbo.Assignment AS a
    JOIN dbo.Customer   AS c ON c.CustomerId   = a.CustomerId
    JOIN dbo.Agreement  AS g ON g.AssignmentId = a.AssignmentId
    ORDER BY c.Name, a.AssignmentId DESC;
END;
GO

-- Opretter opgave OG aftale i én transaktion
CREATE PROCEDURE app.usp_Assignment_Create
    @CustomerId            INT,
    @Title                 NVARCHAR(120),
    @Description           NVARCHAR(1000) = NULL,
    @ValidFrom             DATE,
    @ValidTo               DATE = NULL,
    @HourlyRate            DECIMAL(18,2),
    @TransportBillable     BIT,
    @TransportHourlyRate   DECIMAL(18,2) = NULL,
    @ReportingFrequency    NVARCHAR(20),
    @AgreementDocumentPath NVARCHAR(500) = NULL,
    @AssignmentId          INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        IF (@Title IS NULL OR @Title = N'')
            THROW 50004, N'Opgavens titel skal udfyldes.', 1;

        BEGIN TRANSACTION;

        INSERT INTO dbo.Assignment (CustomerId, Title, Description)
        VALUES (@CustomerId, @Title, @Description);

        SET @AssignmentId = SCOPE_IDENTITY();

        INSERT INTO dbo.Agreement (AssignmentId, ValidFrom, ValidTo, HourlyRate,
                                   TransportBillable, TransportHourlyRate,
                                   ReportingFrequency, AgreementDocumentPath)
        VALUES (@AssignmentId, @ValidFrom, @ValidTo, @HourlyRate,
                @TransportBillable, @TransportHourlyRate,
                @ReportingFrequency, @AgreementDocumentPath);

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

-- Retter en aftale.
-- Foer startdatoen kan alt paa aftalen rettes. Fra startdatoen kan kun slutdato og filsti rettes.
-- Naar tidsregistrering findes (Epic B), laases aftalen ogsaa ved den foerste registrerede time,
-- og slutdatoen skal vaere mindst datoen for den seneste registrerede time.
CREATE PROCEDURE app.usp_Agreement_Update
    @AssignmentId          INT,
    @ValidFrom             DATE,
    @ValidTo               DATE = NULL,
    @HourlyRate            DECIMAL(18,2),
    @TransportBillable     BIT,
    @TransportHourlyRate   DECIMAL(18,2) = NULL,
    @ReportingFrequency    NVARCHAR(20),
    @AgreementDocumentPath NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.Agreement WHERE AssignmentId = @AssignmentId)
        THROW 50008, N'Aftalen findes ikke.', 1;

    IF @ValidTo IS NOT NULL AND @ValidTo < @ValidFrom
        THROW 50011, N'Slutdato må ikke ligge før startdato.', 1;

    -- Er aftalen startet, maa startdato, pris, transport og frekvens ikke aendres
    IF EXISTS (SELECT 1 FROM dbo.Agreement
               WHERE AssignmentId = @AssignmentId
                 AND ValidFrom <= SYSDATETIME()
                 AND (   ValidFrom          <> @ValidFrom
                      OR HourlyRate         <> @HourlyRate
                      OR TransportBillable  <> @TransportBillable
                      OR ReportingFrequency <> @ReportingFrequency
                      OR (TransportHourlyRate IS NULL     AND @TransportHourlyRate IS NOT NULL)
                      OR (TransportHourlyRate IS NOT NULL AND @TransportHourlyRate IS NULL)
                      OR TransportHourlyRate <> @TransportHourlyRate))
        THROW 50012, N'Aftalen er startet. Startdato, pris, transport og rapportering kan ikke længere ændres.', 1;

    UPDATE dbo.Agreement
    SET ValidFrom             = @ValidFrom,
        ValidTo               = @ValidTo,
        HourlyRate            = @HourlyRate,
        TransportBillable     = @TransportBillable,
        TransportHourlyRate   = @TransportHourlyRate,
        ReportingFrequency    = @ReportingFrequency,
        AgreementDocumentPath = @AgreementDocumentPath
    WHERE AssignmentId = @AssignmentId;
END;
GO

-- ------------------------------------------------------------
-- PROCEDURER: OPGAVENOTE
-- ------------------------------------------------------------

-- Dato saettes automatisk til dags dato
CREATE PROCEDURE app.usp_AssignmentNote_Create
    @AssignmentId INT,
    @NoteText     NVARCHAR(MAX),
    @NoteId       INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        IF (@NoteText IS NULL OR @NoteText = N'')
            THROW 50009, N'Notens tekst skal udfyldes.', 1;

        IF NOT EXISTS (SELECT 1 FROM dbo.Assignment WHERE AssignmentId = @AssignmentId)
            THROW 50008, N'Opgaven findes ikke.', 1;

        BEGIN TRANSACTION;

        INSERT INTO dbo.AssignmentNote (AssignmentId, NoteText)
        VALUES (@AssignmentId, @NoteText);

        SET @NoteId = SCOPE_IDENTITY();

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

CREATE PROCEDURE app.usp_AssignmentNote_GetByAssignment
    @AssignmentId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT NoteId, AssignmentId, NoteDate, NoteText
    FROM dbo.AssignmentNote
    WHERE AssignmentId = @AssignmentId
    ORDER BY NoteId DESC;
END;
GO

-- ------------------------------------------------------------
-- RETTIGHEDER
-- ------------------------------------------------------------
-- Appen bruger Windows-login (Trusted_Connection), saa dette er ikke noedvendigt.
-- Fjern kommentartegnene, hvis I senere vil bruge et SQL-login (loginet skal findes foerst).
-- CREATE USER login_doscrm_app FOR LOGIN login_doscrm_app;
-- GRANT EXECUTE ON SCHEMA::app TO login_doscrm_app;
-- GO

-- ============================================================
-- EPIC B: Kalender og Tidsregistrering
-- ============================================================

/* CalendarEvent: Kalenderbegivenhed på én opgave (UC-B1, UC-B4 og UC-B5).
   Sluttid skal ligge efter starttid. */
CREATE TABLE dbo.CalendarEvent (
CalendarEventId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_CalendarEvent PRIMARY KEY,
AssignmentId INT NOT NULL
CONSTRAINT FK_CalendarEvent_Assignment REFERENCES dbo.Assignment(AssignmentId),
EventDate DATE NOT NULL,
StartTime TIME(0) NOT NULL,
EndTime TIME(0) NOT NULL,
Description NVARCHAR(500) NULL,
CONSTRAINT CK_CalendarEvent_Time CHECK (EndTime > StartTime)
);
GO

/* TimeRegistration: Tidsregistrering på én opgave (UC-B2, UC-B3 og UC-B6),
CalendarEventId er tom, når tiden er registreret uden kalenderbegivenhed. */
CREATE TABLE dbo.TimeRegistration (
TimeRegistrationId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_TimeRegistration PRIMARY KEY,
AssignmentId INT NOT NULL 
CONSTRAINT FK_TimeRegistration_Assignment REFERENCES dbo.Assignment(AssignmentId),
CalendarEventId INT NULL
CONSTRAINT FK_TimeRegistration_CalendarEvent REFERENCES dbo.CalendarEvent(CalendarEventId),
RegistrationDate DATE NOT NULL,
ServiceType NVARCHAR(20) NOT NULL,
DurationHours DECIMAL(18,2) NOT NULL,
Description NVARCHAR(500) NULL,
CONSTRAINT CK_TimeRegistration_ServiceType CHECK (ServiceType IN (N'Consulting', N'Transport')),
CONSTRAINT CK_TimeRegistration_Duration CHECK (DurationHours > 0)
);
GO

-- EPIC C (tabeller): staar her, fordi usp_TimeRegistration_GetByAssignment bruger InvoiceId
/* Invoice: Fakturagrundlag paa én opgave og en periode (UC-C2 og UC-C3).
   Priserne er kopieret fra aftalen, naar fakturagrundlaget oprettes.
   Et fakturagrundlag kan ikke rettes eller slettes (der er ingen update- eller delete-procedure). */
CREATE TABLE dbo.Invoice (
    InvoiceId           INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Invoice PRIMARY KEY,
    AssignmentId        INT NOT NULL
        CONSTRAINT FK_Invoice_Assignment REFERENCES dbo.Assignment(AssignmentId),
    CreatedDate         DATE          NOT NULL,
    PeriodFrom          DATE          NOT NULL,
    PeriodTo            DATE          NOT NULL,
    ConsultingHours     DECIMAL(18,2) NOT NULL,
    TransportHours      DECIMAL(18,2) NOT NULL,
    HourlyRate          DECIMAL(18,2) NOT NULL,
    TransportHourlyRate DECIMAL(18,2) NULL,
    Amount              DECIMAL(18,2) NOT NULL,
    CONSTRAINT CK_Invoice_Period          CHECK (PeriodTo >= PeriodFrom),
    CONSTRAINT CK_Invoice_ConsultingHours CHECK (ConsultingHours >= 0),
    CONSTRAINT CK_Invoice_TransportHours  CHECK (TransportHours >= 0),
    CONSTRAINT CK_Invoice_Amount          CHECK (Amount >= 0)
);
GO

/* Registreringen peger paa sit fakturagrundlag. Tom betyder ikke faktureret. */
ALTER TABLE dbo.TimeRegistration
    ADD InvoiceId INT NULL
        CONSTRAINT FK_TimeRegistration_Invoice REFERENCES dbo.Invoice(InvoiceId);
GO


-- -----------------------------------------------------------
-- PROCEDURER: KALENDERBEGIVENHED
-- -----------------------------------------------------------
-- Fejlnumre for Epic B:
--   50013 sluttid skal ligge efter starttid
--   50014 kalenderbegivenheden blev ikke fundet
--   50015 datoen ligger uden for opgavens aftaleperiode
--   50016 datoen ligger i fremtiden (kun tidsregistrering)
--   50017 varigheden skal vaere over 0 og hoejst 24 timer
--   50018 tiden er allerede registreret ud fra begivenheden (samme ydelsestype)
--   50019 tidsregistreringen blev ikke fundet
-- -----------------------------------------------------------

/* Opretter en kalenderbegivenhed (UC-B1) og sender det nye id tilbage.
   Datoen skal ligge inden for opgavens aftaleperiode. */
CREATE PROCEDURE app.usp_CalendarEvent_Create
    @AssignmentId    INT,
    @EventDate       DATE,
    @StartTime       TIME(0),
    @EndTime         TIME(0),
    @Description     NVARCHAR(500) = NULL,
    @CalendarEventId INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.Assignment WHERE AssignmentId = @AssignmentId)
        THROW 50008, N'Opgaven blev ikke fundet.', 1;

    IF @EndTime <= @StartTime
        THROW 50013, N'Sluttid skal ligge efter starttid.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.Agreement
                   WHERE AssignmentId = @AssignmentId
                     AND @EventDate >= ValidFrom
                     AND (ValidTo IS NULL OR @EventDate <= ValidTo))
        THROW 50015, N'Datoen ligger uden for opgavens aftaleperiode.', 1;

    INSERT INTO dbo.CalendarEvent (AssignmentId, EventDate, StartTime, EndTime, Description)
    VALUES (@AssignmentId, @EventDate, @StartTime, @EndTime, @Description);

    SET @CalendarEventId = SCOPE_IDENTITY();
END;
GO

/* Henter kalenderbegivenheder i en periode med kunde, opgave og antal registreringer (UC-B4). */
CREATE PROCEDURE app.usp_CalendarEvent_GetByPeriod
    @FromDate DATE,
    @ToDate   DATE
AS
BEGIN
    SET NOCOUNT ON;

    SELECT ce.CalendarEventId,
           ce.AssignmentId,
           c.Name       AS CustomerName,
           a.Title      AS Title,
           ce.EventDate,
           ce.StartTime,
           ce.EndTime,
           ce.Description,
           COUNT(tr.TimeRegistrationId) AS RegistrationCount
    FROM dbo.CalendarEvent ce
    JOIN dbo.Assignment a ON a.AssignmentId = ce.AssignmentId
    JOIN dbo.Customer   c ON c.CustomerId   = a.CustomerId
    LEFT JOIN dbo.TimeRegistration tr ON tr.CalendarEventId = ce.CalendarEventId
    WHERE ce.EventDate >= @FromDate AND ce.EventDate <= @ToDate
    GROUP BY ce.CalendarEventId, ce.AssignmentId, c.Name, a.Title,
             ce.EventDate, ce.StartTime, ce.EndTime, ce.Description
    ORDER BY ce.EventDate, ce.StartTime;
END;
GO

/* Henter én kalenderbegivenhed med samme kolonner som oversigten (UC-B2 og UC-B5).
   Findes den ikke, er resultatet tomt. */
CREATE PROCEDURE app.usp_CalendarEvent_GetById
    @CalendarEventId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT ce.CalendarEventId,
           ce.AssignmentId,
           c.Name       AS CustomerName,
           a.Title      AS Title,
           ce.EventDate,
           ce.StartTime,
           ce.EndTime,
           ce.Description,
           COUNT(tr.TimeRegistrationId) AS RegistrationCount
    FROM dbo.CalendarEvent ce
    JOIN dbo.Assignment a ON a.AssignmentId = ce.AssignmentId
    JOIN dbo.Customer   c ON c.CustomerId   = a.CustomerId
    LEFT JOIN dbo.TimeRegistration tr ON tr.CalendarEventId = ce.CalendarEventId
    WHERE ce.CalendarEventId = @CalendarEventId
    GROUP BY ce.CalendarEventId, ce.AssignmentId, c.Name, a.Title,
             ce.EventDate, ce.StartTime, ce.EndTime, ce.Description;
END;
GO

/* Retter dato, tid og notat paa en kalenderbegivenhed (UC-B5).
   Begivenheden kan altid rettes. Opgaven kan ikke skiftes. */
CREATE PROCEDURE app.usp_CalendarEvent_Update
    @CalendarEventId INT,
    @EventDate       DATE,
    @StartTime       TIME(0),
    @EndTime         TIME(0),
    @Description     NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.CalendarEvent WHERE CalendarEventId = @CalendarEventId)
        THROW 50014, N'Kalenderbegivenheden blev ikke fundet.', 1;

    IF @EndTime <= @StartTime
        THROW 50013, N'Sluttid skal ligge efter starttid.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.CalendarEvent ce
                   JOIN dbo.Agreement ag ON ag.AssignmentId = ce.AssignmentId
                   WHERE ce.CalendarEventId = @CalendarEventId
                     AND @EventDate >= ag.ValidFrom
                     AND (ag.ValidTo IS NULL OR @EventDate <= ag.ValidTo))
        THROW 50015, N'Datoen ligger uden for opgavens aftaleperiode.', 1;

    UPDATE dbo.CalendarEvent
    SET EventDate   = @EventDate,
        StartTime   = @StartTime,
        EndTime     = @EndTime,
        Description = @Description
    WHERE CalendarEventId = @CalendarEventId;
END;
GO

/* Sletter en kalenderbegivenhed (UC-B5).
   Begivenhedens tidsregistreringer slettes med i samme transaktion. */
CREATE PROCEDURE app.usp_CalendarEvent_Delete
    @CalendarEventId INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        IF NOT EXISTS (SELECT 1 FROM dbo.CalendarEvent WHERE CalendarEventId = @CalendarEventId)
            THROW 50014, N'Kalenderbegivenheden blev ikke fundet.', 1;

        DELETE FROM dbo.TimeRegistration WHERE CalendarEventId = @CalendarEventId;
        DELETE FROM dbo.CalendarEvent    WHERE CalendarEventId = @CalendarEventId;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

-- ---------------------------------------------------
-- PROCEDURER: TIDSREGISTRERING
-- ---------------------------------------------------

/* Opretter en tidsregistrering (UC-B2 og UC-B3) og sender det nye id tilbage.
   @CalendarEventId er tom ved UC-B3.
   Datoen skal ligge inden for aftaleperioden og maa ikke ligge i fremtiden. */
CREATE PROCEDURE app.usp_TimeRegistration_Create
    @AssignmentId       INT,
    @CalendarEventId    INT = NULL,
    @RegistrationDate   DATE,
    @ServiceType        NVARCHAR(20),
    @DurationHours      DECIMAL(18,2),
    @Description        NVARCHAR(500) = NULL,
    @TimeRegistrationId INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.Assignment WHERE AssignmentId = @AssignmentId)
        THROW 50008, N'Opgaven blev ikke fundet.', 1;

    IF @DurationHours <= 0 OR @DurationHours > 24
        THROW 50017, N'Varigheden skal være over 0 og højst 24 timer.', 1;

    IF @RegistrationDate > SYSDATETIME()
        THROW 50016, N'Datoen må ikke ligge i fremtiden.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.Agreement
                   WHERE AssignmentId = @AssignmentId
                     AND @RegistrationDate >= ValidFrom
                     AND (ValidTo IS NULL OR @RegistrationDate <= ValidTo))
        THROW 50015, N'Datoen ligger uden for opgavens aftaleperiode.', 1;

    IF @CalendarEventId IS NOT NULL
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM dbo.CalendarEvent
                       WHERE CalendarEventId = @CalendarEventId
                         AND AssignmentId    = @AssignmentId)
            THROW 50014, N'Kalenderbegivenheden blev ikke fundet.', 1;

        IF EXISTS (SELECT 1 FROM dbo.TimeRegistration
                   WHERE CalendarEventId = @CalendarEventId
                     AND ServiceType     = @ServiceType)
            THROW 50018, N'Tiden er allerede registreret ud fra kalenderbegivenheden.', 1;
    END

    INSERT INTO dbo.TimeRegistration
        (AssignmentId, CalendarEventId, RegistrationDate, ServiceType, DurationHours, Description)
    VALUES
        (@AssignmentId, @CalendarEventId, @RegistrationDate, @ServiceType, @DurationHours, @Description);

    SET @TimeRegistrationId = SCOPE_IDENTITY();
END;
GO

/* Henter tidsregistreringerne paa en opgave, nyeste foerst (UC-B6). */
CREATE PROCEDURE app.usp_TimeRegistration_GetByAssignment
    @AssignmentId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TimeRegistrationId, AssignmentId, CalendarEventId, InvoiceId,
           RegistrationDate, ServiceType, DurationHours, Description
    FROM dbo.TimeRegistration
    WHERE AssignmentId = @AssignmentId
    ORDER BY RegistrationDate DESC, TimeRegistrationId DESC;
END;
GO

/* Retter en tidsregistrering (UC-B7): dato, ydelsestype, varighed og beskrivelse.
   Samme regler som ved oprettelse. Opgave og kobling til begivenhed aendres ikke. */
CREATE PROCEDURE app.usp_TimeRegistration_Update
    @TimeRegistrationId INT,
    @RegistrationDate   DATE,
    @ServiceType        NVARCHAR(20),
    @DurationHours      DECIMAL(18,2),
    @Description        NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.TimeRegistration WHERE TimeRegistrationId = @TimeRegistrationId)
        THROW 50019, N'Tidsregistreringen blev ikke fundet.', 1;

    IF @DurationHours <= 0 OR @DurationHours > 24
        THROW 50017, N'Varigheden skal være over 0 og højst 24 timer.', 1;

    IF @RegistrationDate > SYSDATETIME()
        THROW 50016, N'Datoen må ikke ligge i fremtiden.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.TimeRegistration tr
                   JOIN dbo.Agreement ag ON ag.AssignmentId = tr.AssignmentId
                   WHERE tr.TimeRegistrationId = @TimeRegistrationId
                     AND @RegistrationDate >= ag.ValidFrom
                     AND (ag.ValidTo IS NULL OR @RegistrationDate <= ag.ValidTo))
        THROW 50015, N'Datoen ligger uden for opgavens aftaleperiode.', 1;

    -- En begivenhed kan kun have én registrering pr. ydelsestype
    IF EXISTS (SELECT 1 FROM dbo.TimeRegistration mine
               JOIN dbo.TimeRegistration other ON other.CalendarEventId = mine.CalendarEventId
               WHERE mine.TimeRegistrationId  = @TimeRegistrationId
                 AND other.ServiceType        = @ServiceType
                 AND other.TimeRegistrationId <> @TimeRegistrationId)
        THROW 50018, N'Tiden er allerede registreret ud fra kalenderbegivenheden.', 1;

    UPDATE dbo.TimeRegistration
    SET RegistrationDate = @RegistrationDate,
        ServiceType      = @ServiceType,
        DurationHours    = @DurationHours,
        Description      = @Description
    WHERE TimeRegistrationId = @TimeRegistrationId;
END;
GO

/* Sletter en tidsregistrering (UC-B8). */
CREATE PROCEDURE app.usp_TimeRegistration_Delete
    @TimeRegistrationId INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DELETE FROM dbo.TimeRegistration
    WHERE TimeRegistrationId = @TimeRegistrationId;

    IF @@ROWCOUNT = 0
        THROW 50019, N'Tidsregistreringen blev ikke fundet.', 1;
END;
GO

-- ============================================================
-- EPIC C: Fakturering, timerrapport og overblik
-- ============================================================

/* View til timerrapporten (UC-C1): kunde, opgave og registreringer samlet. */
CREATE VIEW dbo.vw_TimeReport
AS
SELECT c.Name  AS CustomerName,
       a.AssignmentId,
       a.Title AS AssignmentTitle,
       tr.TimeRegistrationId,
       tr.RegistrationDate,
       tr.ServiceType,
       tr.DurationHours,
       tr.Description,
       tr.InvoiceId
FROM dbo.TimeRegistration tr
JOIN dbo.Assignment a ON a.AssignmentId = tr.AssignmentId
JOIN dbo.Customer   c ON c.CustomerId   = a.CustomerId;
GO

-- Fejlnumre for Epic C:
--   50022 opgaven blev ikke fundet, eller den har ingen aftale
--   50023 til-datoen ligger foer fra-datoen
--   50024 der er ingen ufakturerede registreringer i perioden
--   50025 en registrering er aendret eller faktureret, siden oversigten blev vist

/* Henter timerrapporten for en opgave og en periode (UC-C1), sorteret efter dato.
   Rapporten viser ogsaa registreringer, der allerede er faktureret. */
CREATE PROCEDURE app.usp_TimeReport_Get
    @AssignmentId INT,
    @FromDate     DATE,
    @ToDate       DATE
AS
BEGIN
    SET NOCOUNT ON;

    SELECT CustomerName, AssignmentId, AssignmentTitle, TimeRegistrationId,
           RegistrationDate, ServiceType, DurationHours, Description, InvoiceId
    FROM dbo.vw_TimeReport
    WHERE AssignmentId      = @AssignmentId
      AND RegistrationDate >= @FromDate
      AND RegistrationDate <= @ToDate
    ORDER BY RegistrationDate, TimeRegistrationId;
END;
GO

/* Henter registreringerne i perioden, der ikke er faktureret (UC-C2). */
CREATE PROCEDURE app.usp_TimeRegistration_GetUninvoiced
    @AssignmentId INT,
    @FromDate     DATE,
    @ToDate       DATE
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TimeRegistrationId, AssignmentId, CalendarEventId, InvoiceId,
           RegistrationDate, ServiceType, DurationHours, Description
    FROM dbo.TimeRegistration
    WHERE AssignmentId      = @AssignmentId
      AND InvoiceId         IS NULL
      AND RegistrationDate >= @FromDate
      AND RegistrationDate <= @ToDate
    ORDER BY RegistrationDate, TimeRegistrationId;
END;
GO

/* Tæller registreringerne i perioden, der allerede er faktureret (UC-C2, alternativt forloeb 3b). */
CREATE PROCEDURE app.usp_TimeRegistration_CountInvoiced
    @AssignmentId INT,
    @FromDate     DATE,
    @ToDate       DATE
AS
BEGIN
    SET NOCOUNT ON;

    SELECT COUNT(*)
    FROM dbo.TimeRegistration
    WHERE AssignmentId      = @AssignmentId
      AND InvoiceId         IS NOT NULL
      AND RegistrationDate >= @FromDate
      AND RegistrationDate <= @ToDate;
END;
GO

/* Opretter et fakturagrundlag (UC-C2) og sender det nye id tilbage.
   Alt sker i én transaktion: fakturagrundlaget oprettes, registreringerne i perioden uden
   fakturagrundlag markeres, og tallene regnes ud og gemmes.

   Samtidighed: UPDATE laaser de berørte registreringer, indtil COMMIT. Hvis en anden konsulent
   har faktureret eller aendret dem, siden oversigten blev vist, er antal eller timer ikke de
   samme som dem, konsulenten saa (@Expected...), og transaktionen rulles tilbage (fejl 50025).
   Saa kan en registrering ikke faktureres to gange. */
CREATE PROCEDURE app.usp_Invoice_Create
    @AssignmentId            INT,
    @PeriodFrom              DATE,
    @PeriodTo                DATE,
    @ExpectedCount           INT,
    @ExpectedConsultingHours DECIMAL(18,2),
    @ExpectedTransportHours  DECIMAL(18,2),
    @InvoiceId               INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @HourlyRate        DECIMAL(18,2);
    DECLARE @TransportBillable BIT;
    DECLARE @TransportRate     DECIMAL(18,2);
    DECLARE @Count             INT;
    DECLARE @ConsultingHours   DECIMAL(18,2);
    DECLARE @TransportHours    DECIMAL(18,2);
    DECLARE @Amount            DECIMAL(18,2);

    BEGIN TRY
        BEGIN TRANSACTION;

        SELECT @HourlyRate        = HourlyRate,
               @TransportBillable = TransportBillable,
               @TransportRate     = TransportHourlyRate
        FROM dbo.Agreement
        WHERE AssignmentId = @AssignmentId;

        IF @HourlyRate IS NULL
            THROW 50022, N'Opgaven blev ikke fundet eller har ingen aftale.', 1;

        IF @PeriodTo < @PeriodFrom
            THROW 50023, N'Til-datoen må ikke ligge før fra-datoen.', 1;

        -- Fakturagrundlaget oprettes med nul i tallene. De sættes, naar registreringerne er markeret
        INSERT INTO dbo.Invoice
            (AssignmentId, CreatedDate, PeriodFrom, PeriodTo,
             ConsultingHours, TransportHours, HourlyRate, TransportHourlyRate, Amount)
        VALUES
            (@AssignmentId, CAST(SYSDATETIME() AS DATE), @PeriodFrom, @PeriodTo,
             0, 0, @HourlyRate, @TransportRate, 0);

        SET @InvoiceId = SCOPE_IDENTITY();

        -- Markér registreringerne. En registrering, der allerede er faktureret, tages ikke med
        UPDATE dbo.TimeRegistration
        SET InvoiceId = @InvoiceId
        WHERE AssignmentId      = @AssignmentId
          AND InvoiceId         IS NULL
          AND RegistrationDate >= @PeriodFrom
          AND RegistrationDate <= @PeriodTo;

        SELECT @Count           = COUNT(*),
               @ConsultingHours = ISNULL(SUM(CASE WHEN ServiceType = N'Consulting' THEN DurationHours END), 0),
               @TransportHours  = ISNULL(SUM(CASE WHEN ServiceType = N'Transport'  THEN DurationHours END), 0)
        FROM dbo.TimeRegistration
        WHERE InvoiceId = @InvoiceId;

        IF @Count = 0
            THROW 50024, N'Der er ingen registreringer at fakturere.', 1;

        IF @Count <> @ExpectedCount
           OR @ConsultingHours <> @ExpectedConsultingHours
           OR @TransportHours  <> @ExpectedTransportHours
            THROW 50025, N'Registreringerne er ændret. Hent oversigten igen.', 1;

        -- Beloebet: timer x timepris. Transporten tages kun med, hvis den er fakturerbar
        SET @Amount = @ConsultingHours * @HourlyRate;
        IF @TransportBillable = 1
            SET @Amount = @Amount + @TransportHours * ISNULL(@TransportRate, 0);

        UPDATE dbo.Invoice
        SET ConsultingHours = @ConsultingHours,
            TransportHours  = @TransportHours,
            Amount          = @Amount
        WHERE InvoiceId = @InvoiceId;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        SET @InvoiceId = NULL;
        THROW;
    END CATCH
END;
GO

/* Henter alle fakturagrundlag, nyeste foerst (UC-C3). */
CREATE PROCEDURE app.usp_Invoice_GetAll
AS
BEGIN
    SET NOCOUNT ON;

    SELECT i.InvoiceId, i.AssignmentId, c.Name AS CustomerName, a.Title AS AssignmentTitle,
           i.CreatedDate, i.PeriodFrom, i.PeriodTo,
           i.ConsultingHours, i.TransportHours, i.HourlyRate, i.TransportHourlyRate, i.Amount
    FROM dbo.Invoice i
    JOIN dbo.Assignment a ON a.AssignmentId = i.AssignmentId
    JOIN dbo.Customer   c ON c.CustomerId   = a.CustomerId
    ORDER BY i.CreatedDate DESC, i.InvoiceId DESC;
END;
GO

/* Henter registreringerne i ét fakturagrundlag (UC-C3). */
CREATE PROCEDURE app.usp_TimeRegistration_GetByInvoice
    @InvoiceId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TimeRegistrationId, AssignmentId, CalendarEventId, InvoiceId,
           RegistrationDate, ServiceType, DurationHours, Description
    FROM dbo.TimeRegistration
    WHERE InvoiceId = @InvoiceId
    ORDER BY RegistrationDate, TimeRegistrationId;
END;
GO

-- ------------------------------------------------------------
-- OVERBLIK (UC-C4): én læseprocedure pr. gruppe. Ingen af dem aendrer data.
-- ------------------------------------------------------------

/* Gruppe 1: afholdte begivenheder de seneste 30 dage uden registreret tid. */
CREATE PROCEDURE app.usp_Overview_EventsWithoutTime
AS
BEGIN
    SET NOCOUNT ON;

    SELECT ce.CalendarEventId, ce.AssignmentId, c.Name AS CustomerName, a.Title AS AssignmentTitle,
           ce.EventDate, ce.StartTime, ce.EndTime
    FROM dbo.CalendarEvent ce
    JOIN dbo.Assignment a ON a.AssignmentId = ce.AssignmentId
    JOIN dbo.Customer   c ON c.CustomerId   = a.CustomerId
    WHERE ce.EventDate >= DATEADD(DAY, -30, CAST(SYSDATETIME() AS DATE))
      AND (ce.EventDate < CAST(SYSDATETIME() AS DATE)
           OR (ce.EventDate = CAST(SYSDATETIME() AS DATE)
               AND ce.EndTime <= CAST(SYSDATETIME() AS TIME(0))))
      AND NOT EXISTS (SELECT 1 FROM dbo.TimeRegistration tr
                      WHERE tr.CalendarEventId = ce.CalendarEventId)
    ORDER BY ce.EventDate DESC, ce.StartTime DESC;
END;
GO

/* Gruppe 2a: aftaler, der udloeber inden for @Days dage. */
CREATE PROCEDURE app.usp_Overview_ExpiringAgreements
    @Days INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT g.AgreementId, a.AssignmentId, c.Name AS CustomerName, a.Title AS AssignmentTitle, g.ValidTo
    FROM dbo.Agreement g
    JOIN dbo.Assignment a ON a.AssignmentId = g.AssignmentId
    JOIN dbo.Customer   c ON c.CustomerId   = a.CustomerId
    WHERE g.ValidTo >= CAST(SYSDATETIME() AS DATE)
      AND g.ValidTo <= DATEADD(DAY, @Days, CAST(SYSDATETIME() AS DATE))
    ORDER BY g.ValidTo;
END;
GO

/* Gruppe 2b: opgaver uden aftale. Opgave og aftale oprettes sammen (usp_Assignment_Create),
   saa gruppen er normalt tom. Den er med, fordi use casen kraever den. */
CREATE PROCEDURE app.usp_Overview_AssignmentsWithoutAgreement
AS
BEGIN
    SET NOCOUNT ON;

    SELECT a.AssignmentId, c.Name AS CustomerName, a.Title AS AssignmentTitle
    FROM dbo.Assignment a
    JOIN dbo.Customer c ON c.CustomerId = a.CustomerId
    LEFT JOIN dbo.Agreement g ON g.AssignmentId = a.AssignmentId
    WHERE g.AgreementId IS NULL
    ORDER BY c.Name, a.Title;
END;
GO

/* Gruppe 3: ufakturerede timer og transporttimer pr. opgave. */
CREATE PROCEDURE app.usp_Overview_UninvoicedHours
AS
BEGIN
    SET NOCOUNT ON;

    SELECT a.AssignmentId, c.Name AS CustomerName, a.Title AS AssignmentTitle,
           SUM(CASE WHEN tr.ServiceType = N'Consulting' THEN tr.DurationHours ELSE 0 END) AS ConsultingHours,
           SUM(CASE WHEN tr.ServiceType = N'Transport'  THEN tr.DurationHours ELSE 0 END) AS TransportHours
    FROM dbo.TimeRegistration tr
    JOIN dbo.Assignment a ON a.AssignmentId = tr.AssignmentId
    JOIN dbo.Customer   c ON c.CustomerId   = a.CustomerId
    WHERE tr.InvoiceId IS NULL
    GROUP BY a.AssignmentId, c.Name, a.Title
    ORDER BY c.Name, a.Title;
END;
GO

/* Gruppe 4 (GDPR, opbevaringsbegraensning): kunder, hvor den sidste aftale sluttede for mere end
   @Years aar siden, og som stadig har kontaktpersoner. Kunden har ingen aabne aftaler.
   @Years er fristen. Den staar som én konstant i C#. Kontaktpersonerne slettes med usp_ContactPerson_Delete.
   Kunden, opgaverne og registreringerne beholdes (regnskabsmateriale). */
CREATE PROCEDURE app.usp_Overview_PersonalData
    @Years INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT c.CustomerId, c.Name AS CustomerName,
           MAX(g.ValidTo) AS LastAgreementEnd,
           (SELECT COUNT(*) FROM dbo.ContactPerson cp WHERE cp.CustomerId = c.CustomerId) AS ContactPersonCount
    FROM dbo.Customer c
    JOIN dbo.Assignment a ON a.CustomerId   = c.CustomerId
    JOIN dbo.Agreement  g ON g.AssignmentId = a.AssignmentId
    WHERE EXISTS (SELECT 1 FROM dbo.ContactPerson cp WHERE cp.CustomerId = c.CustomerId)
    GROUP BY c.CustomerId, c.Name
    HAVING COUNT(CASE WHEN g.ValidTo IS NULL THEN 1 END) = 0
       AND MAX(g.ValidTo) < DATEADD(YEAR, -@Years, CAST(SYSDATETIME() AS DATE))
    ORDER BY MAX(g.ValidTo);
END;
GO

PRINT N'DOSConsult er bygget.';
GO
SET NOEXEC OFF;
GO

/* ============================================================
   FoerstNulstil - KUN hvis du vil slette ALT og starte forfra.
   Marker blokken, fjern kommentartegnene, og koer den FOER resten.
   Al data i databasen forsvinder.

   USE master;
   ALTER DATABASE DOSConsult SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
   DROP DATABASE DOSConsult;
   GO
   ============================================================ */
