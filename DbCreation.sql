DROP database IF exists `electronics`;
create database if not exists `electronics`;
USE `electronics` ;

-- -----------------------------------------------------
-- Table `electronics`.`categories`
-- -----------------------------------------------------
DROP TABLE IF EXISTS `electronics`.`categories` ;

CREATE TABLE IF NOT EXISTS `electronics`.`categories` (
  `idCategories` INT NOT NULL AUTO_INCREMENT,
  `CategoriesName` VARCHAR(255) NOT NULL,
  PRIMARY KEY (`idCategories`));


-- -----------------------------------------------------
-- Table `electronics`.`manufacturers`
-- -----------------------------------------------------
DROP TABLE IF EXISTS `electronics`.`manufacturers` ;

CREATE TABLE IF NOT EXISTS `electronics`.`manufacturers` (
  `idManufacturers` INT NOT NULL AUTO_INCREMENT,
  `ManufacturersName` VARCHAR(255) NOT NULL,
  PRIMARY KEY (`idManufacturers`));


-- -----------------------------------------------------
-- Table `electronics`.`prodnames`
-- -----------------------------------------------------
DROP TABLE IF EXISTS `electronics`.`prodnames` ;

CREATE TABLE IF NOT EXISTS `electronics`.`prodnames` (
  `idProdnames` INT NOT NULL AUTO_INCREMENT,
  `ProdnamesName` VARCHAR(255) NOT NULL,
  PRIMARY KEY (`idProdnames`));
 


-- -----------------------------------------------------
-- Table `electronics`.`suppliers`
-- -----------------------------------------------------
DROP TABLE IF EXISTS `electronics`.`suppliers` ;

CREATE TABLE IF NOT EXISTS `electronics`.`suppliers` (
  `idSuppliers` INT NOT NULL AUTO_INCREMENT,
  `SuppliersNamel` VARCHAR(255) NOT NULL,
  PRIMARY KEY (`idSuppliers`));
 


-- -----------------------------------------------------
-- Table `electronics`.`userroles`
-- -----------------------------------------------------
DROP TABLE IF EXISTS `electronics`.`userroles` ;

CREATE TABLE IF NOT EXISTS `electronics`.`userroles` (
  `idUserroles` INT NOT NULL,
  `UserrolesName` VARCHAR(255) NOT NULL,
  PRIMARY KEY (`idUserroles`));
 


-- -----------------------------------------------------
-- Table `electronics`.`orderstatus`
-- -----------------------------------------------------
DROP TABLE IF EXISTS `electronics`.`orderstatus` ;

CREATE TABLE IF NOT EXISTS `electronics`.`orderstatus` (
  `idOrderstatus` INT NOT NULL AUTO_INCREMENT,
  `OrderstatusName` VARCHAR(255) NOT NULL,
  PRIMARY KEY (`idOrderstatus`));
 


-- -----------------------------------------------------
-- Table `electronics`.`pvz`
-- -----------------------------------------------------
DROP TABLE IF EXISTS `electronics`.`pvz` ;

CREATE TABLE IF NOT EXISTS `electronics`.`pvz` (
  `idPvz` INT NOT NULL,
  `pvzAdress` VARCHAR(255) NOT NULL,
  PRIMARY KEY (`idPvz`));
 


-- -----------------------------------------------------
-- Table `electronics`.`products`
-- -----------------------------------------------------
DROP TABLE IF EXISTS `electronics`.`products` ;

CREATE TABLE IF NOT EXISTS `electronics`.`products` (
  `idProducts` INT NOT NULL AUTO_INCREMENT,
  `ProductsArticle` VARCHAR(255) NOT NULL,
  `ProductsName` INT NOT NULL,
  `ProductsPrice` DECIMAL(10,2) NOT NULL,
  `ProductsSale` INT NOT NULL,
  `ProductsCount` INT NOT NULL,
  `ProductsDescription` MEDIUMTEXT NULL DEFAULT NULL,
  `ProductsImage` TINYTEXT NULL DEFAULT NULL,
  `ProductsManufId` INT NOT NULL,
  `ProductsCatId` INT NOT NULL,
  `ProductsSuppId` INT NOT NULL,
  PRIMARY KEY (`idProducts`),
  CONSTRAINT `ProdName`
    FOREIGN KEY (`ProductsName`)
    REFERENCES `electronics`.`prodnames` (`idProdnames`),
  CONSTRAINT `ManufId`
    FOREIGN KEY (`ProductsManufId`)
    REFERENCES `electronics`.`manufacturers` (`idManufacturers`),
  CONSTRAINT `CatId`
    FOREIGN KEY (`ProductsCatId`)
    REFERENCES `electronics`.`categories` (`idCategories`),
  CONSTRAINT `SuppId`
    FOREIGN KEY (`ProductsSuppId`)
    REFERENCES `electronics`.`suppliers` (`idSuppliers`));
 


-- -----------------------------------------------------
-- Table `electronics`.`orders`
-- -----------------------------------------------------
DROP TABLE IF EXISTS `electronics`.`orders` ;

CREATE TABLE IF NOT EXISTS `electronics`.`orders` (
  `idOrders` INT NOT NULL AUTO_INCREMENT,
  `OrdersDateOrder` DATE NOT NULL,
  `OrdersDateDelivery` DATE NULL DEFAULT NULL,
  `OrdersCodes` INT NULL DEFAULT NULL,
  `OrdersStatusId` INT NULL DEFAULT NULL,
  `OrdersPvzId` INT NULL DEFAULT NULL,
  PRIMARY KEY (`idOrders`),
  CONSTRAINT `StatusId`
    FOREIGN KEY (`OrdersStatusId`)
    REFERENCES `electronics`.`orderstatus` (`idOrderstatus`),
  CONSTRAINT `PvzId`
    FOREIGN KEY (`OrdersPvzId`)
    REFERENCES `electronics`.`pvz` (`idPvz`));
 


-- -----------------------------------------------------
-- Table `electronics`.`Users`
-- -----------------------------------------------------
DROP TABLE IF EXISTS `electronics`.`Users` ;

CREATE TABLE IF NOT EXISTS `electronics`.`Users` (
  `idUsers` INT NOT NULL AUTO_INCREMENT,
  `UsersLastName` VARCHAR(255) NOT NULL,
  `UsersFirstName` VARCHAR(255) NOT NULL,
  `UsersMiddleName` VARCHAR(255) NULL DEFAULT NULL,
  `UsersEmail` VARCHAR(255) NOT NULL,
  `UsersPassword` VARCHAR(255) NOT NULL,
  `UsersRoleId` INT NOT NULL,
  PRIMARY KEY (`idUsers`),
  CONSTRAINT `RoleId`
    FOREIGN KEY (`UsersRoleId`)
    REFERENCES `electronics`.`userroles` (`idUserroles`));
 


-- -----------------------------------------------------
-- Table `electronics`.`UserOrders`
-- -----------------------------------------------------
DROP TABLE IF EXISTS `electronics`.`UserOrders` ;

CREATE TABLE IF NOT EXISTS `electronics`.`UserOrders` (
  `idUserOrders` INT NOT NULL AUTO_INCREMENT,
  `UserOrdersUserId` INT NULL DEFAULT NULL,
  `UserOrdersOrderId` INT NULL DEFAULT NULL,
  PRIMARY KEY (`idUserOrders`),
  CONSTRAINT `UserId`
    FOREIGN KEY (`UserOrdersUserId`)
    REFERENCES `electronics`.`Users` (`idUsers`),
  CONSTRAINT `OrderId`
    FOREIGN KEY (`UserOrdersOrderId`)
    REFERENCES `electronics`.`orders` (`idOrders`));
 


-- -----------------------------------------------------
-- Table `electronics`.`ProdOrders`
-- -----------------------------------------------------
DROP TABLE IF EXISTS `electronics`.`ProdOrders` ;

CREATE TABLE IF NOT EXISTS `electronics`.`ProdOrders` (
  `idProdOrders` INT NOT NULL AUTO_INCREMENT,
  `ProdOrdersProdId` INT NULL DEFAULT NULL,
  `ProdOrdersOrderId` INT NULL DEFAULT NULL,
  `ProdOrdersCount` INT NULL DEFAULT NULL,
  PRIMARY KEY (`idProdOrders`),
  CONSTRAINT `ProdId`
    FOREIGN KEY (`ProdOrdersProdId`)
    REFERENCES `electronics`.`products` (`idProducts`),
  CONSTRAINT `OrderrId`
    FOREIGN KEY (`ProdOrdersOrderId`)
    REFERENCES `electronics`.`orders` (`idOrders`));