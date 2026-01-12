use ArubaCommSys

update COMM_ProductCategories
   set Name = 'Taglia dei Server Dedicati Virtuali - OpenStack'
 where ProductCategoryCode = 'VDS-OPENSTACK-SIZE'

update COMM_ProductCategories
   set Name = 'Server Dedicato Virtuale (VDS) - OpenStack'
 where ProductCategoryCode = 'VDS-OPENSTACK'
 
 update COMM_Products
    set Name = 'Server Dedicato Virtuale (VDS) - OpenStack',
	    DisplayName = 'Server Dedicato Virtuale (VDS) - OpenStack'
 where ProductCode = 'VDS1_22D'

 update COMM_Products
    set Name = 'VDS - A101 (1 vCPU, 2 GB RAM,  20 GB NVMe)',
	    DisplayName = 'VDS - A101 (1 vCPU, 2 GB RAM,  20 GB NVMe)'
 where ProductCode = 'VDS101_22D'

 update COMM_Products
    set Name = 'VDS - A102 (2 vCPU, 4 GB RAM,  80 GB NVMe)',
	    DisplayName = 'VDS - A102 (2 vCPU, 4 GB RAM,  80 GB NVMe)'
 where ProductCode = 'VDS102_22D'

 update COMM_Products
    set Name = 'VDS - A103 (4 vCPU, 8 GB RAM, 120 GB NVMe)',
	    DisplayName = 'VDS - A103 (4 vCPU, 8 GB RAM, 120 GB NVMe)'
 where ProductCode = 'VDS103_22D'