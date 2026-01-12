
db.DeliveryData.find({ "ContractCode": { "$exists": false } }).forEach(function (element) {
	element.ContractCode = null;
	db.DeliveryData.save(element); 
});

db.DeliveryData.find({ "UniqueContextCode" : { "$exists" : false } }).forEach(function(element) { 
	element.UniqueContextCode = null;
	db.DeliveryData.save(element); 
});


db.NotificationEvents.find({ "ContractCode" : { "$exists" : false } }).forEach(function(element) { 
	element.ContractCode = null;
	db.NotificationEvents.save(element); 
});

db.NotificationEvents.find({ "UniqueContextCode" : { "$exists" : false } }).forEach(function(element) { 
	element.UniqueContextCode = null;
	db.NotificationEvents.save(element); 
});


if(!db.DeliveryData.getIndexes().find(function(el){ return el.name === "idx_ContractCode"; })){ db.DeliveryData.createIndex({ContractCode: 1},{name: "idx_ContractCode"}); }
if(!db.DeliveryData.getIndexes().find(function(el){ return el.name === "idx_UniqueContextCode"; })){ db.DeliveryData.createIndex({UniqueContextCode: 1},{name: "idx_UniqueContextCode"}); }

if(!db.NotificationEvents.getIndexes().find(function(el){ return el.name === "idx_ServiceTypeCode"; })){ db.NotificationEvents.createIndex({ServiceTypeCode: 1},{name: "idx_ServiceTypeCode"}); }
if(!db.NotificationEvents.getIndexes().find(function(el){ return el.name === "idx_NotificationTypeCode"; })){ db.NotificationEvents.createIndex({NotificationTypeCode: 1},{name: "idx_NotificationTypeCode"}); }
if(!db.NotificationEvents.getIndexes().find(function(el){ return el.name === "idx_OrderID"; })){ db.NotificationEvents.createIndex({OrderID: 1},{name: "idx_OrderID"}); }
if(!db.NotificationEvents.getIndexes().find(function(el){ return el.name === "idx_ServiceID"; })){ db.NotificationEvents.createIndex({ServiceID: 1},{name: "idx_ServiceID"}); }
if(!db.NotificationEvents.getIndexes().find(function(el){ return el.name === "idx_ContractCode"; })){ db.NotificationEvents.createIndex({ContractCode: 1},{name: "idx_ContractCode"}); }
if(!db.NotificationEvents.getIndexes().find(function(el){ return el.name === "idx_UniqueContextCode"; })){ db.NotificationEvents.createIndex({UniqueContextCode: 1},{name: "idx_UniqueContextCode"}); }
