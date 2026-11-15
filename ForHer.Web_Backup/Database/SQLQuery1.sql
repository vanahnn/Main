
USE FashionStoreDB;
GO

SELECT
    TABLE_NAME AS TenBang,
    COLUMN_NAME AS TenCot,
    DATA_TYPE AS KieuDuLieu,
    CHARACTER_MAXIMUM_LENGTH AS DoDai,
    IS_NULLABLE AS ChoPhepNull
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME IN (
    'Categories',
    'Products',
    'Users',
    'Stores',
    'Orders',
    'OrderDetails'
)
ORDER BY TABLE_NAME, ORDINAL_POSITION;
