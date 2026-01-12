
db.DeliveryData.find({ "CertificationTypeID": { "$exists": false } }).forEach(function (element) {
	element.CertificationTypeID = NumberInt(0);
	db.DeliveryData.save(element); 
});

if(!db.DeliveryData.getIndexes().find(function(el){ return el.name === "idx_CertificationTypeID"; })){ db.DeliveryData.createIndex({CertificationTypeID: 1},{name: "idx_CertificationTypeID"}); }
