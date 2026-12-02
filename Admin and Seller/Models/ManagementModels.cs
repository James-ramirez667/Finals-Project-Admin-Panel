namespace Admin_and_Seller.Models;

public class Product { public int Id {get;set;} public string Name {get;set;}=""; public string Category {get;set;}="Vegetables"; public decimal Price {get;set;} public string Unit {get;set;}="kg"; public int Stock {get;set;} public string Photo {get;set;}=""; }
public class Order { public int Id {get;set;} public string Buyer {get;set;}=""; public string Item {get;set;}=""; public int Quantity {get;set;} public decimal Total {get;set;} public string Status {get;set;}="Pending"; public string DeliveryStatus {get;set;}="Not dispatched"; }
public class Seller { public int Id {get;set;} public string FarmName {get;set;}=""; public string Owner {get;set;}=""; public string Location {get;set;}=""; public string Description {get;set;}=""; public string Contact {get;set;}=""; public string Status {get;set;}="Pending"; }
public class BuyerAccount { public int Id {get;set;} public string Name {get;set;}=""; public string Email {get;set;}=""; public string Status {get;set;}="Active"; }
