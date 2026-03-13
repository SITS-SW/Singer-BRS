app.controller('DirectBookingCtrl', function ($scope, $http, $window, $location, $ngConfirm, $interval, $timeout, $filter) {

    $scope.SelectedBank = null;
    $scope.selectedItems = [];
    $scope.selectedItem = null;
    $scope.selectedItemsAll = [];
    $scope.FilterdSTMTTransList = [];
    $scope.FilterSelecteddSTMTTransList = [];
    $scope.listCustomerPayment = [];
    $scope.AddedPayments = [];
    $scope.AddedTransListAll = [];
    $scope.SelectedPayments = [];
    $scope.AddedSupPayments = [];
    $scope.SelectedSupPayments = [];
    $scope.AddedAdvances = [];
    $scope.SelectedSupAdvances = [];
    $scope.AddedSupAdvances = [];
    $scope.SelectedAdvances = [];
    $scope.AddedDCs = [];
    $scope.SelectedDCs = [];
    $scope.prevId = 0;

    $scope.AddedSupDCs = [];
    $scope.SelectedSupDCs = [];
    $scope.AddedTransList = [];
    $scope.SelectedStatement = null;
    $scope.SelectedType = null;
    $scope.listbankAccount = [];
    $scope.UnmatchTnxList = [];
    $scope.POINumber = "";
    $scope.LastPOI = "";
    $scope.Comment = "";
    $scope.Count = [];
    $scope.submitted = false;
    $scope.coustomer = false;
    $scope.supplier = false;
    $scope.DocumentNo = "";
    $scope.fromDate = "";
    $scope.toDate = "";
    $scope.bookingDate = "";
    $scope.fromAmount = 0;
    $scope.toAmount = 0;
    $scope.toAmountAll = 0;
    $scope.totAmount = 0;
    $scope.balAmount = 0;
    $scope.prevId = 0;
    $scope.oldBookingAmount = 0;
    $scope.AuthCode = "";
    $scope.LastPOI = "";
    $scope.ExistDocumentNo = "";
    $scope.ExistingBookingList = [];
    $scope.FilTereRemoveList = [];
    $scope.Statements = [{ Id: 1, Value: "CC Statement" }, { Id: 2, Value: "Bank Statement" }];
    $scope.BookingTypes = [{ Id: 1, Value: "Customer Payment" }, { Id: 2, Value: "Supplier Payment" }];
    $scope.newRow = {}; // New row object for capturing user input
    $scope.showEmptyRow = false;
    $scope.currentPage = 1; // Default page
    $scope.itemsPerPage = 10; // Limit per page
    $scope.currencyType = 'LKR';
    $scope.currencyRate = 1;
    $scope.ifsSubmitted = false;
    $scope.remarks = '';
    $scope.currencyList = [
        { code: 'LKR', name: 'Sri Lankan Rupee' },
        { code: 'USD', name: 'United States Dollar' },
        { code: 'EUR', name: 'Euro' },
        { code: 'GBP', name: 'British Pound' },
        { code: 'INR', name: 'Indian Rupee' },
        { code: 'AUD', name: 'Australian Dollar' },
        { code: 'CAD', name: 'Canadian Dollar' },
        { code: 'JPY', name: 'Japanese Yen' },
        { code: 'CHF', name: 'Swiss Franc' },
        { code: 'CNY', name: 'Chinese Yuan' },
        // Add more currencies as needed
    ];

    $scope.AccountList = [{ id: 1, AccNo: "1002001", description: "Inter Bank Transfers" },
    { id: 2, AccNo: "1007011", description: "Receivable from Employees - Salaries & Wages Control - Management Staff" },
    { id: 3, AccNo: "3000812", description: "Withholding From Employees - MSPS Loans - Field Staff" },
    { id: 4, AccNo: "3002101", description: "Accrued - Salaries" },
    { id: 5, AccNo: "3002301", description: "Accrued - Interest" },
    { id: 6, AccNo: "3002401", description: "Accrued - Rent" },
    { id: 7, AccNo: "3002402", description: "Accrued - Rent Control A/C" },
    { id: 8, AccNo: "3002701", description: "Accrued - MSPS & ETF" },
    { id: 9, AccNo: "3002705", description: "AAccrued - MSPS to Field Staff - Interim A/C" },
    { id: 10, AccNo: "3010299", description: "Accrued - Provisions" },
    { id: 11, AccNo: "7005613", description: "Cost of Sales - Other - Price Variance" },
    { id: 12, AccNo: "8000006", description: "Commissions - Credit Card" },
    { id: 13, AccNo: "8002000", description: "Employee Benefits - MSPS & ETF - Field Staff" },
    { id: 14, AccNo: "8050000", description: "Salaries - Staff" },
    { id: 15, AccNo: "8050002", description: "Salaries - Casual" },
    { id: 16, AccNo: "8053001", description: "Employee Benefits - MSPS & ETF" },
    { id: 17, AccNo: "8066004", description: "Bank Charges- Other than Interest" },
    { id: 18, AccNo: "8100001", description: "Interest Expenses - Interest Bearing Loans and Borrowings" },
    { id: 19, AccNo: "8130001", description: "Interest Income - Other" },
    { id: 20, AccNo: "8130056", description: "Interest Income - Related parties" }];

    $scope.init = function () {
        $scope.GetBankMasterList();
        //$scope.GetUnMatchTransaction();
    }
    //type check
    function BookingTypeChange(id) {
        var result = {};


        if (id == 1) {
            result.URL = "SearchCustomerPayments";
            result.List = "listCustomerPayment";
            result.Popup = "#CusPaymentModel";
            result.SelectedList = "SelectedPayments";
            result.AddedList = "AddedPayments";
            result.typeName = "CP"
        } else if (id == 2) {
            result.URL = "SearchCustomerAdvances";
            result.List = "listCustomerAdvances";
            result.Popup = "#CusAdvanceModel";
            result.SelectedList = "SelectedAdvances";
            result.AddedList = "AddedAdvances";
            result.typeName = "CA"
        } else if (id == 3) {
            result.URL = "CustDirectCashPaymanets";
            result.List = "listCustomerDC";
            result.Popup = "#CusDCModel";
            result.SelectedList = "SelectedDCs";
            result.AddedList = "AddedDCs";
            result.typeName = "CD"
        } else if (id == 4) {
            result.URL = "SearchSupplierPayments";
            result.List = "listSupplierPayment";
            result.Popup = "#SupPaymentModel";
            result.SelectedList = "SelectedSupPayments";
            result.AddedList = "AddedSupPayments";
            result.typeName = "SP"
        }
        else if (id == 5) {
            result.URL = "SearchSupplierAdvances";
            result.List = "listSupplierAdvances";
            result.Popup = "#SupAdvanceModel";
            result.SelectedList = "SelectedSupAdvances";
            result.AddedList = "AddedSupAdvances";
            result.typeName = "SA"
        }
        else {
            result.URL = "SupplierDirectCashPaymanets";
            result.List = "listSupplierDCs";
            result.Popup = "#SupDCModel";
            result.SelectedList = "SelectedSupDCs";
            result.AddedList = "AddedSupDCs";
            result.typeName = "SD"
        }

        return result;
    };

    $scope.addNewRecord = function (id) {
        var BookingType = BookingTypeChange(id);
        var dynamicListName = BookingType.AddedList;

        // Check if there is any record with submitted: false in the list
        var hasUnsubmittedRecord = $scope[dynamicListName].some(function (item) {
            return item.submitted === false;
        });

        if (hasUnsubmittedRecord) {
            $scope.MSGAlert("",
                "Please complete the current record before adding a new one.",
                false,
                "red",
                "btn-red");
        } else {
            // Proceed to add the new record if no unsubmitted record is found
            var newRecord = {
                INVOICE_DATE: '',           // Default empty value for Date
                INVOICE_NO: '',             // Default empty value for Invoice No
                INVOICE_SERIES: '',         // Default empty value for Invoice Series
                IDENTITY: '',               // Default empty value for Identity
                OPEN_AMOUNT: 0,
                BOOKING_AMOUNT: 0,             // Default zero value for Open Amount
                PAYTERM: '',
                CODE_A: '',
                CODE_B: '',
                CODE_C: '',
                REMARKS: '',
                isReadonly: false,          // Initially, fields are editable
                submitted: false            // Initially, not submitted
            };
            $scope[dynamicListName].push(newRecord);
        }
    };

    // Function to toggle the edit mode (Add/Remove)
   $scope.toggleEdit = function (item, id, st) {

    if (st == 5) {
        // Validate that all fields are filled before enabling Remove button
        if (item.OPEN_AMOUNT) {
            item.isReadonly = true;  // Once fields are filled, make them readonly
            item.submitted = true;
            if ($scope.SelectedType.Id == 2 && id == 2) {
                var bokAmount = item.OPEN_AMOUNT * -1;
                item.isReadonly = true;  // Once fields are filled, make them readonly
                item.submitted = true;

                $scope.balAmount = $scope.balAmount + bokAmount;
            }
            else {
                item.isReadonly = true;  // Once fields are filled, make them readonly
                item.submitted = true;

                $scope.balAmount = $scope.balAmount + item.OPEN_AMOUNT;
            }


        } else {
            $scope.MSGAlert("",
                "Please fill all the fields.",
                false,
                "red",
                "btn-red");
        }
    }
    if (st == 0) {
        if (item.INVOICE_NO && item.OPEN_AMOUNT) {
            item.isReadonly = true;  // Once fields are filled, make them readonly
            item.submitted = true;
            if ($scope.SelectedType.Id == 2 && id == 2) {
                var bokAmount = item.OPEN_AMOUNT * -1;
                item.isReadonly = true;  // Once fields are filled, make them readonly
                item.submitted = true;

                $scope.balAmount = $scope.balAmount + bokAmount;
            }
            else {
                item.isReadonly = true;  // Once fields are filled, make them readonly
                item.submitted = true;

                $scope.balAmount = $scope.balAmount + item.OPEN_AMOUNT;
            }


        } else {
            $scope.MSGAlert("",
                "Please fill all the fields.",
                false,
                "red",
                "btn-red");
        }
    }
};

    $scope.toggleEdit1 = function (item) {

        if (item.BOOKING_AMOUNT > item.OPEN_AMOUNT) {
            $scope.MSGAlert(
                "",
                "Please Check Open Amounts and Booking Amounts.",
                false,
                "red",
                "btn-red"
            );
        }
        else {
            if ($scope.SelectedType.Id == 2) {
                var bokAmount = item.BOOKING_AMOUNT * -1;
                item.isReadonly = true;  // Once fields are filled, make them readonly
                item.submitted = true;

                $scope.balAmount = $scope.balAmount + bokAmount;
            }
            else {
                item.isReadonly = true;  // Once fields are filled, make them readonly
                item.submitted = true;

                $scope.balAmount = $scope.balAmount + item.BOOKING_AMOUNT;
            }

        }

    };



    // common payment list model popup
    $scope.GetCommonBookingsList = function (CustomerID, id) {

        if (CustomerID && CustomerID.trim() !== "") {


            var BookingType = BookingTypeChange(id);
            var dynamicListName = BookingType.List;
            var addeddynamicListName = BookingType.AddedList;
            $scope[dynamicListName] = [];

            /*             var customerID = int(CustomerID);*/

            var post = $http({
                method: "POST",
                url: WebApiBaseUri + "DirectBooking/" + BookingType.URL,
                dataType: 'json',
                data: { CustomerID: CustomerID },
                headers: { "Content-Type": "application/json" }
            });

            post.then(function (response) {

                $scope[dynamicListName] = response.data;
                console.log("list", response.data);

                // Show the modal
                $(BookingType.Popup).modal('show');

            });


            post.error(function (data, status) {
                $scope.submitted = false;
            });

        } else {
            $scope.MSGAlert("",
                "Please enter a valid ID.",
                false,
                "red",
                "btn-red");
        }
    };


    // common payment model select method 
    $scope.ChangebookingSelected = function (item, id, IsSelected) {
        var BookingType = BookingTypeChange(id);
        var dynamicListName = BookingType.SelectedList;

        if (IsSelected) {
            // Check if INVOICE_DATE exists and convert it
            if (item.INVOICE_DATE) {
                // Extract the timestamp from the string (removes the "/Date(" and ")/")
                var timestamp = item.INVOICE_DATE.match(/\/Date\((\d+)\)\//);
                if (timestamp && timestamp[1]) {
                    // Convert the timestamp to a Date object
                    item.INVOICE_DATE = new Date(parseInt(timestamp[1]));
                }
            }
            // Add item to selectedItems array if it's selected
            $scope[dynamicListName].push(item);
        } else {
            // Remove item from selectedItems array if it's unselected
            var index = $scope[dynamicListName].indexOf(item);
            if (index !== -1) {
                $scope[dynamicListName].splice(index, 1);
            }
        }

        console.log('Selected Items:', $scope[dynamicListName]); // Log the selected items array
    };


    $scope.BaseRemoveSelected = function (item, id) {
        var BookingType = BookingTypeChange(id);
        var dynamicListName = BookingType.AddedList;
        if (id == 1 || id == 4) {
            if ($scope.SelectedType.Id == 2) {
                var bokAmount = item.BOOKING_AMOUNT * -1;
                $scope.balAmount = $scope.balAmount - bokAmount;
            }
            else {
                $scope.balAmount = $scope.balAmount - item.BOOKING_AMOUNT;
            }

        }
        else if (id == 6) {
            $scope.balAmount = $scope.balAmount - item.OPEN_AMOUNT;
        }
        else {
            if ($scope.SelectedType.Id == 2) {
                var bokAmount = item.OPEN_AMOUNT * -1;
                $scope.balAmount = $scope.balAmount - bokAmount;
            }
            else {
                $scope.balAmount = $scope.balAmount - item.OPEN_AMOUNT;
            }

        }


        // Find the index of the item in the AddedTransList
        var index = $scope[dynamicListName].indexOf(item);

        // If the item exists, remove it from the list
        if (index !== -1) {
            $scope[dynamicListName].splice(index, 1);
        }
    }


    //commond method for add popups

    $scope.AddSelectedBookings = function (id) {
        var BookingType = BookingTypeChange(id);
        var dynamicListName = BookingType.SelectedList;
        var AddeddynamicListName = BookingType.AddedList;
        if ($scope[dynamicListName].length > 0) {

            angular.forEach($scope[dynamicListName], function (item) {
                // Check if the item with the same INVOICE_NO already exists in the list
                var exists = $scope[AddeddynamicListName].some(function (existingItem) {
                    return existingItem.INVOICE_NO === item.INVOICE_NO;
                });

                // If a record with the same INVOICE_NO exists, show an alert
                if (exists) {
                    $scope.MSGAlert("",
                        "Record with INVOICE_NO " + item.INVOICE_NO + " already exists in the list.",
                        false,
                        "red",
                        "btn-red");
                } else {
                    // Add the item to the list if no duplicate INVOICE_NO

                    $scope[AddeddynamicListName].push(item);
                }
            });
            $scope[dynamicListName] = [];
            console.log($scope[AddeddynamicListName]);
            $(BookingType.Popup).modal('hide');

        }

    }



    $scope.onBookingAmountChange = function (item, index) {
        let totalBookingAmount = 0;
        angular.forEach($scope.AddedPayments, function (item) {
            totalBookingAmount += parseFloat(item.BOOKING_AMOUNT) || 0;
        });

        angular.forEach($scope.AddedAdvances, function (item) {
            totalBookingAmount += parseFloat(item.BOOKING_AMOUNT) || 0;
        });

        angular.forEach($scope.AddedAdvances, function (item) {
            totalBookingAmount += parseFloat(item.BOOKING_AMOUNT) || 0;
        });


        $scope.balAmount = $scope.total - totalBookingAmount;
    };
    //submit method for selected bookings

 $scope.CheckSessionSave = function () {
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "Authentication/CheckSessionSave",
            dataType: 'json',
            data: { UserId: $scope.userid },
            headers: { "Content-Type": "application/json" }
        });

        post.success(function (data, status) {

            if (data === true) {
               $scope.AllSubmisson();
            }
            else
            {
    $scope.MSGAlert2(
    "",
    "Session Expired !, Please Log In",
    WebApiBaseUri + 'Authentication/Index',
    "red",
    "btn-red"
);
             
        
             } 

        });
        post.error(function (data, status) {

        });

    }


    $scope.AllSubmisson = function () {
        $scope.submitted = true;
        // Flags to track whether type 1 or type 4 records are present
        var hasCustomerPayment = false;
        var hasSupplierPayment = false;
        $scope.ifsSubmitted = true;

        // Initialize the total amount to 0
        $scope.totAmountAll = 0;
        $scope.selectedItemsAll = [];

        // Loop through IDs 1, 2, and 3 for customer payment types
        for (var id = 1; id <= 6; id++) {
            var BookingType = BookingTypeChange(id);
            var AddeddynamicListName = BookingType.AddedList;

            if ($scope[AddeddynamicListName].length > 0) {
                // Loop through the dynamic list for the current id
                angular.forEach($scope[AddeddynamicListName], function (item) {
                    item.typeName = BookingType.typeName;
                    item.type = id;
                    $scope.selectedItemsAll.push(item); // Add item to selectedItemsAll array
                });
            }

        }

        $scope.totAmountAll = 0;

        // Loop through selectedItemsAll to check conditions and calculate total amount
        for (var i = 0; i < $scope.selectedItemsAll.length; i++) {
            var item = $scope.selectedItemsAll[i];

            // Check if the item has type 1 or type 4
            if (item.type === 1) {
                hasCustomerPayment = true;
                $scope.totAmountAll += (item.BOOKING_AMOUNT);
            }
            else if (item.type === 4) {
                hasSupplierPayment = true;
                $scope.totAmountAll += (item.BOOKING_AMOUNT);
            }
            else {
                $scope.totAmountAll += (item.OPEN_AMOUNT);
            }


            // Calculate the total amount (CreditAmount - DebitAmount)

        }
        if ($scope.AddedTransList.length === 0) {
            $scope.MSGAlert("",
                "At least one Statement is required for add booking.",
                false,
                "red",
                "btn-red");
            $scope.ifsSubmitted = false;
            $scope.submitted = false;
            return;  // Exit the function if type 1 condition is not met
        }
        // commented by kasun
        // Check if conditions for $scope.customer and $scope.supplier are met
        /** if ($scope.customer && !hasCustomerPayment) {
             $scope.MSGAlert("",
                 "At least one record with Payment type is required for customers payments.",
                 false,
                 "red",
                 "btn-red");
             $scope.ifsSubmitted = false;
             return;  // Exit the function if type 1 condition is not met
         } **/

        if ($scope.customer && hasCustomerPayment) {

            for (let i = 0; i < $scope.AddedPayments.length; i++) {
                let item = $scope.AddedPayments[i];
                if (item.BOOKING_AMOUNT > item.OPEN_AMOUNT) {
                    $scope.MSGAlert(
                        "",
                        "Please Check Open Amounts and Booking Amounts.",
                        false,
                        "red",
                        "btn-red"
                    );
                    $scope.ifsSubmitted = false;
                    $scope.submitted = false;

                    return; // Now this will exit the whole function
                }
            }

        }


        // commented by kasun
        /**  if ($scope.supplier && !hasSupplierPayment) {
              $scope.MSGAlert("",
                  "At least one record with Payment type is required for supplier payments.",
                  false,
                  "red",
                  "btn-red");
              $scope.ifsSubmitted = false;
              return;  // Exit the function if type 4 condition is not met
          } **/

        if (Math.abs($scope.totAmount) != Math.abs($scope.totAmountAll)) {
            $scope.MSGAlert("",
                "Need Match  Booking totals.",
                false,
                "red",
                "btn-red");
            $scope.ifsSubmitted = false;
            $scope.submitted = false;

            return;  // Exit the function if type 4 condition is not met $scope.bookingDate
        }
        if ($scope.bookingDate == "") {
            $scope.MSGAlert("",
                "Need Select Transaction Date.",
                false,
                "red",
                "btn-red");
            $scope.ifsSubmitted = false;
            $scope.submitted = false;

            return;  // Exit the function if type 4 condition is not met $scope.bookingDate
        }
        console.log('Total Amount:', $scope.selectedItemsAll);

        var docNo = "0";
        var statementId = 0;
        var drcrType = 0;



        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "DirectBooking/SendToIFSAsync",
            dataType: 'json',
            data: { invoices: $scope.selectedItemsAll, trans: $scope.AddedTransList, type: $scope.SelectedStatement.Id, transDate: $scope.bookingDate, bank: $scope.SelectedBank.ID, cType: $scope.currencyType, cRate: $scope.currencyRate, remarks: $scope.remarks },
            headers: { "Content-Type": "application/json" }
        });

        post.then(function (response) {
            $scope.submitted = false;

            var result = response.data;

            if (result != "Error") {


                $scope.SelectedBank = null;
                $scope.selectedItems = [];
                $scope.selectedItem = null;
                $scope.selectedItemsAll = [];
                $scope.FilterdSTMTTransList = [];
                $scope.FilterSelecteddSTMTTransList = [];
                $scope.listCustomerPayment = [];
                $scope.AddedPayments = [];
                $scope.AddedTransListAll = [];
                $scope.SelectedPayments = [];
                $scope.AddedSupPayments = [];
                $scope.SelectedSupPayments = [];
                $scope.AddedAdvances = [];
                $scope.SelectedSupAdvances = [];
                $scope.AddedSupAdvances = [];
                $scope.SelectedAdvances = [];
                $scope.AddedDCs = [];
                $scope.SelectedDCs = [];
                $scope.AddedSupDCs = [];
                $scope.SelectedSupDCs = [];
                $scope.AddedTransList = [];
                $scope.SelectedStatement = null;
                $scope.SelectedType = null;
                $scope.UnmatchTnxList = [];
                $scope.POINumber = "";
                $scope.Comment = "";
                $scope.Count = [];
                $scope.submitted = false;
                $scope.coustomer = false;
                $scope.supplier = false;
                $scope.DocumentNo = "";
                $scope.fromDate = "";
                $scope.toDate = "";
                $scope.bookingDate = "";
                $scope.fromAmount = 0;
                $scope.toAmount = 0;
                $scope.toAmountAll = 0;
                $scope.totAmount = 0;
                $scope.balAmount = 0;
                $scope.prevId = 0;
                $scope.AuthCode = "";
                $scope.LastPOI = "";
                $scope.ExistDocumentNo = "";
                $scope.ExistingBookingList = [];
                $scope.FilTereRemoveList = [];
                $scope.newRow = {}; // New row object for capturing user input
                $scope.showEmptyRow = false;
                $scope.currencyType = 'LKR';
                $scope.currencyRate = 1;
                $scope.remarks = '';

                $scope.CustomerId = '';
                $scope.supplier = false;
                $scope.customer = false;
                $scope.LastPOI = result;

                // Show the modal
                $scope.MSGAlert("",
                    "Bookings added Successfully  " + result,
                    false,
                    "green",
                    "btn-green");
            } else {

                // Show the modal
                $scope.MSGAlert("",
                    "Failed to Add Bookings.",
                    false,
                    "red",
                    "btn-red");
            }



        });


        post.error(function (data, status) {
            $scope.submitted = false;
        });
        $scope.ifsSubmitted = false;
        // If all conditions are met, continue with submission logic
        console.log('Total Amount:', $scope.totAmountAll);
        // Proceed with the submission logic here (e.g., API call, etc.)
    };



    $scope.GetBankMasterList = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "DirectBooking/GetBankMasterList",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.listbankAccount = response.data;
        });
        post.error(function (data, status) {
            $scope.submitted = false;

        });

    }
    $scope.GetUnMatchTransaction = function () {
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "DirectBooking/GetUnmatchTransactionDetails",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.submitted = false;
            //$scope.UnmatchTnxList = [];
            $scope.UnmatchTnxList = response.data;
            if (response.data.length === 0) {
                $scope.MSGAlert("",
                    "No Data Found!",
                    false,
                    "red",
                    "btn-red");
            }
        });
        post.error(function (data, status) {
            $scope.submitted = false;
            $scope.MSGAlert("", "Retrieve Failed !", false, "red", "btn-red");
        });
    }

    $scope.SaveApproval = function () {
        $scope.submitted = true;
        $scope.FilTeredTnxBookinglList = $filter('filter')($scope.UnmatchTnxList, { IsSelected: true });
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "DirectBooking/UpdateTnxBookingDetails",
            dataType: 'json',
            data: { listTnxUnmatch: $scope.FilTeredTnxBookinglList },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            if (response.data != "Error") {
                $scope.submitted = false;
                var post = $http({
                    method: "POST",
                    url: WebApiBaseUri + "DirectBooking/GetUnmatchTnxDetailsByBankID",
                    dataType: 'json',
                    data: {
                        bankID: $scope.SelectedBank.ID, DocumentNo: $scope.DocumentNo, fromDate: $scope.fromDate, toDate: $scope.toDate,
                        fromAmount: $scope.fromAmount, toAmount: $scope.toAmount, AuthCode: $scope.AuthCode, StatemntID: $scope.SelectedStatement.Id
                    },
                    headers: { "Content-Type": "application/json" }
                });
                post.then(function (response) {
                    $scope.submitted = false;
                    $scope.UnmatchTnxList = [];
                    $scope.UnmatchTnxList = response.data;

                });
                $scope.LastPOI = response.data;
                $scope.MSGAlert("", "Transaction Booking Successfully Saved ! " + response.data, false, "green", "btn-green");
            }
            else {
                $scope.MSGAlert("", "Submit Failed !", false, "red", "btn-red");
            }

        });
        post.error(function (data, status) {
            $scope.submitted = false;
            $scope.MSGAlert("", "Submit Failed !", false, "red", "btn-red");

        });

    }

    $scope.ChangeSTMTIsSelected = function (selectSTMT) {
        console.log("stmt", selectSTMT);
        if (selectSTMT.IsPopSelected) {

            if (selectSTMT === 0) {
                $scope.totAmount -= selectSTMT.DebitAmount;
            } else {
                $scope.totAmount += selectSTMT.CreditAmount;
            }
            $scope.FilterSelecteddSTMTTransList.push(selectSTMT);



        } else {
            const index = $scope.FilterSelecteddSTMTTransList.indexOf(selectSTMT);
            if (index > -1) {
                $scope.FilterSelecteddSTMTTransList.splice(index, 1);  // Remove the item from the array
            }
            // Remove item from selectedItems array if it's unselected


            if (selectSTMT === 0) {
                $scope.totAmount += selectSTMT.DebitAmount;
            } else {
                $scope.totAmount -= selectSTMT.CreditAmount;
            }


        }

    }
    // Initialize an empty array to store selected items


    //// This function will add/remove items from the selectedItems array
    //$scope.ChangeBookingSelected = function (item) {
    //    if (item.IsPopSelected) {
    //        // Add item to selectedItems array if it's selected
    //        $scope.selectedItems.push(item);
    //    } else {
    //        // Remove item from selectedItems array if it's unselected
    //        var index = $scope.selectedItems.indexOf(item);
    //        if (index !== -1) {
    //            $scope.selectedItems.splice(index, 1);
    //        }
    //    }

    //    console.log('Selected Items:', $scope.selectedItems); // Log the selected items array
    //};

    $scope.ChangeBookingSelected = function (item) {
        if (item.IsPopSelected) {
            // If no item is selected yet, allow selection
            //if ($scope.selectedItems.length === 0) {
            //    $scope.selectedItems.push(item);
            //    $scope.selectedItem = item;
            //} else {
            //    // If an item is already selected, unselect the previous one and select the new one
            //    $scope.selectedItems[0] = item;
            //}

            $scope.selectedItems.push(item);

            // Disable other checkboxes once one is selected
            $scope.disableCheckboxes = true;
        } else {
            // Remove item from selectedItems array if it's unselected
            var index = $scope.selectedItems.indexOf(item);
            $scope.selectedItem = null;
            if (index !== -1) {
                $scope.selectedItems.splice(index, 1);
            }

            // Enable all checkboxes when nothing is selected
            $scope.disableCheckboxes = false;
        }

        console.log('Selected Items:', $scope.selectedItems); // Log the selected items array
    };


    $scope.AddBookingSelected = function () {

        if ($scope.selectedItems.length > 0) {

            // Loop through each item in selectedItems and push them to AddedTransList
            if ($scope.SelectedStatement.Id == 1) {
                angular.forEach($scope.selectedItems, function (item) {
                    var exists = $scope.AddedTransList.some(function (existingItem) {
                        return existingItem.CC_ID === item.CC_ID;
                    });

                    // If a record with the same INVOICE_NO exists, show an alert
                    if (exists) {
                        $scope.MSGAlert("",
                            "Record with DocumentNO " + item.DocumentNo + " already exists in the list.",
                            false,
                            "red",
                            "btn-red");
                    } else {
                        $scope.totAmount += item.CreditAmount - item.DebitAmount;
                        $scope.AddedTransList.push(item);
                        // Hide the modal after adding the items
                        $("#BookingInfoModel").modal('hide');
                    }

                });
                $scope.selectedItems = [];
            }
            if ($scope.SelectedStatement.Id == 2) {
                angular.forEach($scope.selectedItems, function (item) {
                    var exists = $scope.AddedTransList.some(function (existingItem) {
                        return existingItem.BS_ID === item.BS_ID;
                    });

                    // If a record with the same INVOICE_NO exists, show an alert
                    if (exists) {
                        $scope.MSGAlert("",
                            "Record with DocumentNO " + item.DocumentNo + " already exists in the list.",
                            false,
                            "red",
                            "btn-red");
                    } else {
                        $scope.totAmount += item.CreditAmount - item.DebitAmount;
                        $scope.AddedTransList.push(item);
                        // Hide the modal after adding the items
                        $("#BookingInfoModel").modal('hide');
                    }

                });
                $scope.selectedItems = [];
            }







        }
    }


    $scope.RemoveBookingSelected = function (item) {
        var cr = false;
        var db = false;
        angular.forEach($scope.AddedTransList, function (currentItem) {
            // Check if CreditAmount is greater than 0
            if (currentItem.CreditAmount > 0) {
                cr = true;  // Set cr to true if any CreditAmount > 0
            }

            // Check if DebitAmount is greater than 0
            if (currentItem.DebitAmount > 0) {
                db = true;  // Set db to true if any DebitAmount > 0
            }
        });
        // Find the index of the item in the AddedTransList
        var index = $scope.AddedTransList.indexOf(item);

        // If the item exists, remove it from the list
        if (index !== -1) {
            if (cr && db) {
                $scope.AddedTransList.splice(index, 1);
                if (item.CreditAmount > 0) {
                    $scope.totAmount -= item.CreditAmount;
                }
                if (item.DebitAmount > 0) {
                    $scope.totAmount += item.DebitAmount;
                }
            } else {
                $scope.AddedTransList.splice(index, 1);
                $scope.totAmount -= item.CreditAmount
                $scope.totAmount += item.DebitAmount;

            }

        }
    }

    $scope.SearchUnMatchedListByBank = function () {
        $scope.submitted = true;
        $scope.UnmatchTnxList = [];
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "DirectBooking/GetUnmatchTnxDetailsByBankID",
            dataType: 'json',
            data: {
                bankID: $scope.SelectedBank.ID, DocumentNo: $scope.DocumentNo, fromDate: $scope.fromDate, toDate: $scope.toDate,
                fromAmount: $scope.fromAmount, toAmount: $scope.toAmount, AuthCode: $scope.AuthCode, StatemntID: $scope.SelectedStatement.Id
            },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.submitted = false;
            $scope.UnmatchTnxList = response.data;
            if (response.data.length === 0) {
                $scope.MSGAlert("",
                    "No Data Found!",
                    false,
                    "red",
                    "btn-red");
            }
            else {
                $("#BookingInfoModel").modal('show');
            }

        });
        post.error(function (data, status) {
            $scope.submitted = false;
            $scope.MSGAlert("", "Retrieve Failed !", false, "red", "btn-red");
        });
    }

    $scope.ReserveTransActionsCheck = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "TransactionMatching/ReserveTransActionsCheck",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {

            if (response.data == true) {
                $scope.SearchUnMatchedListByBank();
            }
            else {

                $scope.MSGAlert("",
                    "Please Try Again Later, Outo Process is Ongoing!",
                    false,
                    "red",
                    "btn-red");
            }
        });
        post.error(function (data, status) {
            $scope.Submitted = false;
        });

    }

    $scope.SerachExistingBooking = function () {
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "DirectBooking/SerachExistingBooking",
            dataType: 'json',
            data: {
                DocumentNo: $scope.ExistDocumentNo
            },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.submitted = false;
            $scope.ExistingBookingList = [];
            $scope.ExistingBookingList = response.data;
            if (response.data.length === 0) {
                $scope.MSGAlert("",
                    "No Data Found!",
                    false,
                    "red",
                    "btn-red");
            }

        });
        post.error(function (data, status) {
            $scope.submitted = false;
            $scope.MSGAlert("", "Retrieve Failed !", false, "red", "btn-red");
        });
    }



    $scope.UpdateTransactionBooking = function () {

        switch ($scope.FormValidateApproval()) {
            case 0:
                $scope.FilTeredTnxBookinglList = $filter('filter')($scope.UnmatchTnxList, { IsSelected: true });
                $scope.CheckSaveApproval();
                break;
            case 1:
                $scope.MSGAlert("",
                    "Please Select any Transaction Booking !",
                    false,
                    "red",
                    "btn-red");
                break;

            case 2:
                $scope.MSGAlert("",
                    "POI Number Required !",
                    false,
                    "red",
                    "btn-red");
                break;

            //case 3:
            //    $scope.MSGAlert("",
            //        "Comment Required !",
            //        false,
            //        "red",
            //        "btn-red");
            //    break;
        }
    }

    $scope.RemoveTransactionBooking = function () {

        $scope.FilTereRemoveList = $filter('filter')($scope.ExistingBookingList, { IsSelected: true });
        if ($filter('filter')($scope.ExistingBookingList, { IsSelected: true }).length === 0) {
            $scope.MSGAlert("",
                "Please Select any Transaction to Remove !",
                false,
                "red",
                "btn-red");

        }
        else {
            $scope.RemoveSelectedTrans();
        }
    }
    $scope.RemoveSelectedTrans = function () {
        $scope.submitted = true;
        $scope.FilTereRemoveList = $filter('filter')($scope.ExistingBookingList, { IsSelected: true });
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "DirectBooking/RemoveSelectedTrans",
            dataType: 'json',
            data: { listTnxRemove: $scope.FilTereRemoveList },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            if (response.data == true) {
                $scope.submitted = false;
                $scope.ClearRemove();
                $scope.MSGAlert("", "Transaction Booking Successfully Removed !", false, "green", "btn-green");

            }
            else {
                $scope.submitted = false;
                $scope.MSGAlert("", "Submit Failed !", false, "red", "btn-red");
            }

        });
        post.error(function (data, status) {
            $scope.submitted = false;
            $scope.MSGAlert("", "Submit Failed !", false, "red", "btn-red");

        });

    }




    $scope.CheckSaveApproval = function () {
        $scope.submitted = true;
        $scope.FilTeredTnxBookinglList = $filter('filter')($scope.UnmatchTnxList, { IsSelected: true });
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "DirectBooking/CheckSaveApproval",
            dataType: 'json',
            data: { listTnxUnmatch: $scope.FilTeredTnxBookinglList },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            if (response.data == true) {
                $scope.submitted = false;
                $scope.SaveApproval();
            }
            else {
                $scope.MSGAlert("", "Matched POI No Exist in the List !", false, "red", "btn-red");
                $scope.submitted = false;
            }

        });
        post.error(function (data, status) {
            $scope.submitted = false;
            $scope.MSGAlert("", "Submit Failed !", false, "red", "btn-red");

        });

    }

    $scope.FormValidateApproval = function () {

        $scope.FilTeredTnxBookinglList = $filter('filter')($scope.UnmatchTnxList, { IsSelected: true });
        if ($filter('filter')($scope.UnmatchTnxList, { IsSelected: true }).length === 0) {
            return 1;

        }
        //if ($filter('filter')($scope.UnmatchTnxList, { IsSelected: true }).length > 0) {

        //    for (var i = 0; i < $scope.FilTeredTnxBookinglList.length; i++) {

        //        var poi_Number = $scope.FilTeredTnxBookinglList[i].POINumber;
        //        //var Remarks = $scope.FilTeredTnxBookinglList[i].Comment;

        //        if (poi_Number === "") {

        //            return 2;
        //        }
        //        //if (Remarks === "") {

        //        //    return 3;
        //        //}
        //    }
        // }
        return 0;
    }

    $scope.SearchValidate = function () {
        var AmountRegex = /-?[0-9]+/;
        if ($scope.SelectedBank === null) {
            return 1;
        }
        if ($scope.fromAmount == null) {
            return 2;
        }
        if ($scope.toAmount == null) {
            return 3;
        }
        if (!AmountRegex.test($scope.fromAmount)) {
            return 4;
        }
        if (!AmountRegex.test($scope.toAmount)) {
            return 5;
        }
        if ($scope.toAmount == 0) {
            return 6;
        }
        if ($scope.fromDate == "") {
            return 7;

        }
        if ($scope.toDate == "") {
            return 8;

        }
        if (new Date($scope.toDate) < new Date($scope.fromDate)) {
            return 9;

        }
        if ($scope.SelectedStatement == null) {
            return 10;
        }

        return 0;
    }

    $scope.ValidatAndSearch = function () {
        $scope.LastPOI = "";
        switch ($scope.SearchValidate()) {
            case 0:
                $scope.ReserveTransActionsCheck();
                break;
            case 1:
                $scope.MSGAlert("",
                    "Please Select Bank !",
                    false,
                    "red",
                    "btn-red");
                break;

            case 2:
                $scope.MSGAlert("",
                    "Please Enter From Amount !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 3:
                $scope.MSGAlert("",
                    "Please Enter To Amount !",
                    false,
                    "red",
                    "btn-red");
                break;

            case 4:
                $scope.MSGAlert("",
                    "Please Enter Valid From Amount !",
                    false,
                    "red",
                    "btn-red");
                break;

            case 5:
                $scope.MSGAlert("",
                    "Please Enter Valid To Amount !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 6:
                $scope.MSGAlert("",
                    "To amount should be greater than Zero !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 7:
                $scope.MSGAlert("",
                    "Please enter From Date !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 8:
                $scope.MSGAlert("",
                    "Please enter to Date !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 9:
                $scope.MSGAlert("",
                    "To Date should be greater than From Date !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 10:
                $scope.MSGAlert("",
                    "Please Select Statement !",
                    false,
                    "red",
                    "btn-red");
                break;
        }
    }

    $scope.ClearForm = function () {
        $scope.GetBankMasterList();
        //$scope.GetUnMatchTransaction();
        $scope.SelectedBank = null;
        $scope.DocumentNo = "";
        $scope.fromDate = "";
        $scope.toDate = "";
        $scope.fromAmount = 0;
        $scope.toAmount = 0;
        $scope.AuthCode = "";
        $scope.UnmatchTnxList = [];
        $scope.LastPOI = "";
    }


    $scope.ClearFormS = function () {


        $scope.selectedItems = [];
        $scope.selectedItem = null;
        $scope.selectedItemsAll = [];
        $scope.FilterdSTMTTransList = [];
        $scope.FilterSelecteddSTMTTransList = [];
        $scope.listCustomerPayment = [];
        $scope.AddedPayments = [];
        $scope.AddedTransListAll = [];
        $scope.SelectedPayments = [];
        $scope.AddedSupPayments = [];
        $scope.SelectedSupPayments = [];
        $scope.AddedAdvances = [];
        $scope.SelectedSupAdvances = [];
        $scope.AddedSupAdvances = [];
        $scope.SelectedAdvances = [];
        $scope.AddedDCs = [];
        $scope.SelectedDCs = [];
        $scope.AddedSupDCs = [];
        $scope.SelectedSupDCs = [];
        $scope.AddedTransList = [];
        $scope.SelectedType = null;
        $scope.UnmatchTnxList = [];
        $scope.POINumber = "";
        $scope.Comment = "";
        $scope.Count = [];
        $scope.submitted = false;
        $scope.coustomer = false;
        $scope.supplier = false;
        $scope.DocumentNo = "";
        $scope.bookingDate = "";
        $scope.toAmountAll = 0;
        $scope.totAmount = 0;
        $scope.balAmount = 0;
        $scope.prevId = 0;
        $scope.AuthCode = "";
        $scope.LastPOI = "";
        $scope.ExistDocumentNo = "";
        $scope.ExistingBookingList = [];
        $scope.FilTereRemoveList = [];
        $scope.newRow = {}; // New row object for capturing user input
        $scope.showEmptyRow = false;
        $scope.currencyType = 'LKR';
        $scope.currencyRate = 1;
        $scope.remarks = '';

        $scope.CustomerId = '';
        $scope.supplier = false;
        $scope.customer = false;
    }


    $scope.ClearRemove = function () {
        $scope.ExistDocumentNo = "";
        $scope.ExistingBookingList = [];

    }
    $scope.BookingTypeChange = function (id) {

        $scope.AddedPayments = [];
        $scope.AddedSupPayments = [];
        $scope.AddedAdvances = [];
        $scope.AddedSupAdvances = [];
        $scope.AddedDCs = [];
        $scope.AddedSupDCs = [];
        $scope.SelectedPayments = [];
        $scope.SelectedSupPayments = [];
        $scope.SelectedSupAdvances = [];
        $scope.SelectedAdvances = [];
        $scope.SelectedDCs = [];
        $scope.SelectedSupDCs = [];

        $scope.CustomerId = "";
        $scope.AdvancesCustomerId = "";
        $scope.DCCustomerId = "";
        $scope.SupPaymentCustomerId = "";
        $scope.SupAdvanceCustomerId = "";
        $scope.SupDCCustomerId = "";



        if (id == 1) {
            if ($scope.prevId == 2) {
                $scope.toAmountAll = 0;
                $scope.totAmount = 0;
                $scope.balAmount = 0;
                $scope.LastPOI = "";

                $scope.AddedTransList = [];
            }
            $scope.prevId = 1;
            $scope.customer = true;
            $scope.supplier = false;
        }
        else if (id == 2) {

            if ($scope.prevId == 1) {
                $scope.toAmountAll = 0;
                $scope.totAmount = 0;
                $scope.balAmount = 0;
                $scope.LastPOI = "";

                $scope.AddedTransList = [];
            }
            $scope.prevId = 2;
            $scope.supplier = true;
            $scope.customer = false;
        }
        else {
            $scope.supplier = false;
            $scope.customer = false;
            $scope.toAmountAll = 0;
            $scope.totAmount = 0;
            $scope.balAmount = 0;
            $scope.LastPOI = "";

            $scope.AddedTransList = [];
        }


    }

$scope.MSGAlert2 = function (msgTitle, msgContent, redirectUrl, msgType, msgButton) {
    $ngConfirm({
        title: msgTitle,
        icon: 'fa fa-info-circle',
        theme: 'material',
        content: msgContent,
        animation: 'RotateXR',
        type: msgType,
        closeAnimation: 'scale',
        buttons: {
            OK: {
                btnClass: msgButton,
                action: function () {
                    $window.location.pathname = redirectUrl;
                    return true;
                }
            }
        }
    });
};

    $scope.MSGAlert = function (msgTitle, msgContent, isRedirectHome, msgType, msgButton) {
        $ngConfirm({
            title: msgTitle,
            icon: 'fa fa-info-circle',
            theme: 'material',
            content: msgContent,
            animation: 'RotateXR',
            type: msgType,
            closeAnimation: 'scale',
            buttons: {
                OK: {
                    btnClass: msgButton,
                    action: function () {
                        if (isRedirectHome)
                            $scope.RedirectToHome();
                        return true;
                    }
                }
            }
        });
    };






});