app.controller('GenerateBatchCtrl', function ($scope, $http, $window, $location, $ngConfirm, $interval, $timeout, $filter) {


    $scope.Submitted = false;
    $scope.SelectedMode = null;
    $scope.ModeList = [{ id: 1, type: "Bank difference" }, { id: 2, type: "Value difference" }, { id: 3, type: "CC Commision" }];
    $scope.DocumentNo = "";
    $scope.SelectedAccount = null;
    $scope.Remarks = "";
    $scope.StartDate = "";
    $scope.EndDate = "";
    $scope.PendingBatchDetailList = [];
    $scope.IFSSentBatchList = [];
    $scope.visibleSend = true;
    $scope.visibelExport = false;
    $scope.FilterdPendingTransList = [];
    $scope.FilterdIFSTransList = [];

    var init = function () {
        var url = window.location.href;
        var type = url.split('/');
        var id = '';
        // alert(type.length);
        if (WebApiBaseUri === "/") {
            if (type.length > 1) {
                id = type[5];
            }
        } else {
            if (type.length > 1) {
                id = type[6];
            }
        }

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "Authentication/GetLayoutControlDetail",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });

        post.then(function (response) {

            $scope.CurrentUserId = response.data.UserId;
            $scope.CurrentUserName = response.data.FirstName;
            $scope.CurrentUserEmployeeType = response.data.EmployeeType;
            $scope.CurrentUserDept = response.data.Department;
            $scope.GetActiveBankMaster();

        });
        post.error(function (data, status) {

        });


    };

   

    $scope.ClearButtonClicked = function () {


        $scope.SelectedAccount = null;
        $scope.StartDate = "";
        $scope.EndDate = "";
        $scope.TransactionInquiryList = [];
        $scope.SelectedMode = null;
        $scope.Remarks = "";
        $scope.TransactionGLList = [];
        $scope.TransactionStatementList = [];
        $scope.Amount = 0;
        $scope.CBTotal = 0;
        $scope.STMTTotal = 0;
        $scope.FilterdGLTransList = [];
        $scope.FilterdSTMTTransList = [];
    }
        

    $scope.StartDateChange = function () {

        $scope.Remarks = "";
        $scope.TransactionGLList = [];
        $scope.TransactionStatementList = [];
        $scope.CBTotal = 0;
        $scope.STMTTotal = 0;
        $scope.FilterdGLTransList = [];
        $scope.FilterdSTMTTransList = [];
       
    }
    $scope.EndDateChange = function () {

        $scope.Remarks = "";
        $scope.TransactionGLList = [];
        $scope.TransactionStatementList = [];
        $scope.CBTotal = 0;
        $scope.STMTTotal = 0;
        $scope.FilterdGLTransList = [];
        $scope.FilterdSTMTTransList = [];
        
    }
    $scope.ClearAllButtonClicked = function () {
        $scope.Remarks = "";
        $scope.TransactionGLList = [];
        $scope.TransactionStatementList = [];
        $scope.CBTotal = 0;
        $scope.STMTTotal = 0;
        $scope.FilterdGLTransList = [];
        $scope.FilterdSTMTTransList = [];
     
    }



    $scope.SelectedModeChange = function () {
        if ($scope.SelectedMode != null) {
            $scope.GetLastCretatedDate($scope.SelectedMode.id);
            $scope.PendingBatchDetailList = [];
            $scope.IFSSentBatchList = [];
            //$scope.GetPendingBatchToIFS();
            //$scope.GetBatchesSentIfs();
            $scope.GetPendingIFSBatch($scope.SelectedMode.id);
            $scope.GetIFSSentBatch($scope.SelectedMode.id);
        }
        else {
            $scope.PendingBatchDetailList = [];
            $scope.IFSSentBatchList = [];
        }

        $scope.Remarks = "";
        $scope.FilterdGLTransList = [];
        $scope.FilterdSTMTTransList = [];

    }

    $scope.BankChange = function () {
        $scope.Remarks = "";
        $scope.TransactionGLList = [];
        $scope.TransactionStatementList = [];
        $scope.CBTotal = 0;
        $scope.STMTTotal = 0;
        $scope.FilterdGLTransList = [];
        $scope.FilterdSTMTTransList = [];
    }



    $scope.ValidateAndSent = function () {

        $scope.FilterdPendingTransList = $filter('filter')($scope.PendingBatchDetailList, { IsSelected: true });
        if ($scope.FilterdPendingTransList.length > 0) {
           
            var Allselected = true;
            for (var i = 0; i < $scope.FilterdPendingTransList.length; i++) {

                var BatchNo = $scope.FilterdPendingTransList[i].BatchNo;
                $scope.PendingSelectList = $filter('filter')($scope.FilterdPendingTransList, function (value, index) { return value.BatchNo == BatchNo; });
                $scope.AllPendingList = $filter('filter')($scope.PendingBatchDetailList, function (value, index) { return value.BatchNo == BatchNo; });
                if ($scope.PendingSelectList.length != $scope.AllPendingList.length) {
                    Allselected = false;

                }

            }
            if (Allselected == true) {
                if ($scope.SelectedMode.id == 1) {
                    $scope.STMTTotal = 0;
                    for (var i = 0; i < $scope.PendingSelectList.length; i++) {
                        $scope.STMTTotal = $scope.STMTTotal + $scope.PendingSelectList[i].Amount;
                        $scope.STMTTotal = parseFloat($scope.STMTTotal.toFixed(2));
                    }
                   
                    if ($scope.STMTTotal == 0) {
                        $scope.SentToIFS();
                    }
                    else {
                         
                            $scope.MSGAlert("",
                                "Sum amount not equal to zero !",
                                false,
                                "red",
                                "btn-red");
                        
                    }
                }
                else {
                    $scope.SentToIFS();
                }
               
            }
            else {
                $scope.MSGAlert("",
                    "Please Select All Items of Releavant Batch(s) !",
                    false,
                    "red",
                    "btn-red");
            }

        }
        else {
            $scope.MSGAlert("",
                "Please Select Transaction(s) !",
                false,
                "red",
                "btn-red");
        }
    }



    $scope.ValidateAndExport = function () {

        $scope.FilterdIFSTransList = $filter('filter')($scope.IFSSentBatchList, { IsSelected: true });
        if ($scope.FilterdIFSTransList.length > 0) {


            $scope.GenrateExcel();
        }
        else {
            $scope.MSGAlert("",
                "Please Select Transaction(s) !",
                false,
                "red",
                "btn-red");
        }
    }

    $scope.SentToIFS = function () {
        $scope.Submitted = true;
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "GenerateBatch/SentToIFS",
            dataType: 'json',
            data: { FilteredPendinList: $scope.FilterdPendingTransList},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            // $scope.PendingBatchDetailList = response.data;
            $scope.Submitted = false;
            $scope.BatchExportDetailOptions = {
                columnDefs: [{ field: 'BatchNo', width: '200' },
                { field: 'BankName', width: '250' },
                { field: 'Amount', width: '250' }
                ],
                enableGridMenu: true,
                enableSelectAll: true,
                enableColumnResize: true,
                exporterCsvFilename: 'Batch Reference.csv',
                exporterPdfDefaultStyle: { fontSize: 10 },
                exporterPdfTableStyle: { margin: [30, 30, 30, 30] },
                exporterPdfTableHeaderStyle: { fontSize: 12, bold: true, italics: true, color: 'black' },
                exporterPdfHeader: { text: "Batch Reference", style: 'headerStyle' },
                exporterPdfFooter: function (currentPage, pageCount) {
                    return { text: currentPage.toString() + ' of ' + pageCount.toString(), style: 'footerStyle' };
                },
                exporterPdfCustomFormatter: function (docDefinition) {
                    docDefinition.styles.headerStyle = { fontSize: 22, bold: true };
                    docDefinition.styles.footerStyle = { fontSize: 10, bold: true };
                    return docDefinition;
                },
                exporterPdfOrientation: 'portrait',
                exporterPdfPageSize: 'LETTER',
                exporterPdfMaxGridWidth: 500,
                exporterCsvLinkElement: angular.element(document.querySelectorAll(".custom-csv-link-location")),
                onRegisterApi: function (gridApi) {
                    $scope.gridApi = gridApi;
                }
            };

            $scope.BatchExportDetailOptions.data = response.data;

            $("#BatchExportModel").modal('show');

        });
        post.error(function (data, status) {
            $scope.Submitted = false;

        });

    }

    $scope.GenrateExcel = function () {
        $scope.Submitted = true;
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "GenerateBatch/GenrateExcel",
            dataType: 'json',
            data: { FilteredIFSPendinList: $scope.FilterdIFSTransList },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            // $scope.PendingBatchDetailList = response.data;
            $scope.Submitted = false;
            $scope.BatchExportDetailOptions = {
                columnDefs: [{ field: 'BatchNo', width: '200' },
                { field: 'BankName', width: '250' },
                { field: 'Amount', width: '250' }
                ],
                enableGridMenu: true,
                enableSelectAll: true,
                enableColumnResize: true,
                exporterCsvFilename: 'Batch Reference.csv',
                exporterPdfDefaultStyle: { fontSize: 10 },
                exporterPdfTableStyle: { margin: [30, 30, 30, 30] },
                exporterPdfTableHeaderStyle: { fontSize: 12, bold: true, italics: true, color: 'black' },
                exporterPdfHeader: { text: "Batch Reference", style: 'headerStyle' },
                exporterPdfFooter: function (currentPage, pageCount) {
                    return { text: currentPage.toString() + ' of ' + pageCount.toString(), style: 'footerStyle' };
                },
                exporterPdfCustomFormatter: function (docDefinition) {
                    docDefinition.styles.headerStyle = { fontSize: 22, bold: true };
                    docDefinition.styles.footerStyle = { fontSize: 10, bold: true };
                    return docDefinition;
                },
                exporterPdfOrientation: 'portrait',
                exporterPdfPageSize: 'LETTER',
                exporterPdfMaxGridWidth: 500,
                exporterCsvLinkElement: angular.element(document.querySelectorAll(".custom-csv-link-location")),
                onRegisterApi: function (gridApi) {
                    $scope.gridApi = gridApi;
                }
            };

            $scope.BatchExportDetailOptions.data = response.data;

            $("#BatchExportModel").modal('show');

        });
        post.error(function (data, status) {
            $scope.Submitted = false;

        });

    }



   
    $scope.GetActiveBankMaster = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "GenerateBatch/GetActiveBankMaster",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.ActiveBankList = [];
            $scope.ActiveBankList = response.data;

        });
        post.error(function (data, status) {
            $scope.Submitted = false;

        });

    }
    $scope.GetLastCretatedDate = function (modeId) {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "GenerateBatch/GetLastCretatedDate",
            dataType: 'json',
            data: { ModeId: modeId },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.LastCreatedDate = response.data;

        });
        post.error(function (data, status) {
            $scope.Submitted = false;

        });

    }

    $scope.GetPendingIFSBatch = function (modeId) {
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "GenerateBatch/GetPendingIFSBatch",
            dataType: 'json',
            data: { ModeId: modeId },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.PendingBatchDetailList = response.data;

        });
        post.error(function (data, status) {
            $scope.Submitted = false;

        });

    }



    $scope.GetPendingBatchToIFS = function () {
        $scope.visibleSend = true;
        $scope.visibelExport = false;
        if ($scope.SelectedMode != null) {
            $scope.GetPendingIFSBatch($scope.SelectedMode.id);
        }
        else {
            $scope.PendingBatchDetailList = [];
        }



    }
    $scope.GetBatchesSentIfs = function () {
        $scope.visibleSend = false;
        $scope.visibelExport = true;
        if ($scope.SelectedMode != null) {
            $scope.GetIFSSentBatch($scope.SelectedMode.id);
        }
        else {
            $scope.IFSSentBatchList = [];
        }
    }

    $scope.GetIFSSentBatch = function (modeId) {
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "GenerateBatch/GetIFSSentBatch",
            dataType: 'json',
            data: { ModeId: modeId },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.IFSSentBatchList = response.data;

        });
        post.error(function (data, status) {
            $scope.Submitted = false;

        });

    }



    $scope.ValidateAndProcess = function () {


        if ($scope.StartDate == "") {
            $scope.MSGAlert("",
                "Please Enter Start Date !",
                false,
                "red",
                "btn-red");
        }
        else if ($scope.EndDate == "") {
            $scope.MSGAlert("",
                "Please Enter End Date !",
                false,
                "red",
                "btn-red");
        }
        else if (new Date($scope.EndDate) < new Date($scope.StartDate)) {
            $scope.MSGAlert("",
                "Invalid Date Range !",
                false,
                "red",
                "btn-red");
        }

        else if ($scope.SelectedMode == null) {
            $scope.MSGAlert("",
                "Please Select a Payment Mode !",
                false,
                "red",
                "btn-red");
        }
       
        else {
            var SelectedModeId;
            var selectedAcoountId;

            $scope.Submitted = true;
            $scope.ProcessShow = true;
            SelectedModeId = 0;
            selectedAcoountId = 0;

            var post = $http({
                method: "POST",
                url: WebApiBaseUri + "GenerateBatch/ProcessBatch",
                dataType: 'json',
                data: { BankId: selectedAcoountId, ModeId: $scope.SelectedMode.id, StartDate: $scope.StartDate, EndDate: $scope.EndDate, note: $scope.Remarks },
                headers: { "Content-Type": "application/json" }
            });
            post.then(function (response) {
                $scope.Submitted = false;
                $scope.ProcessShow = false;
                if (response.data == "No Data Found") {
                    $scope.MSGAlert("",
                        "No data Found !",
                        false,
                        "red",
                        "btn-red");
                    $scope.Submitted = false;
                }
                else if (response.data == "Error") {
                    $scope.MSGAlert("",
                        "Process Failed !",
                        false,
                        "red",
                        "btn-red");
                    $scope.Submitted = false;
                }
                else {
                    $scope.MSGAlert("",
                        "Batch Successfully Processed !",
                        false,
                        "green",
                        "btn-green");
                    $scope.ClearForm();
                }


            });
            post.error(function (data, status) {
                $scope.Submitted = false;
                $scope.ProcessShow = false;
                $scope.MSGAlert("",
                    "Submit Failed !",
                    false,
                    "red",
                    "btn-red");
            });



        }
    }

    $scope.ValidateDateRange = function () {
        var endDay = new Date($scope.EndDate);
        var startDay = new Date($scope.StartDate);
        var duration = endDay - startDay;
        var diffDate = (endDay - startDay) / (1000 * 60 * 60 * 24);
        var days = Math.round(diffDate);
        if (days > 30) {
            return true;
        }
        return false;
    }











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


    $scope.BatchExportDetailOptions = {};
    //Locker Key Detail Model

    $scope.BatchExportDetailOptions = {
        columnDefs: [{ field: 'BatchNo', width: '200' },
        { field: 'BankName', width: '250' },
        { field: 'Amount', width: '250' }
        ],
        enableGridMenu: true,
        enableSelectAll: true,
        exporterCsvFilename: 'Batch Reference.csv',
        exporterPdfDefaultStyle: { fontSize: 10 },
        exporterPdfTableStyle: { margin: [30, 30, 30, 30] },
        exporterPdfTableHeaderStyle: { fontSize: 12, bold: true, italics: true, color: 'black' },
        exporterPdfHeader: { text: "Batch Reference ", style: 'headerStyle' },
        exporterPdfFooter: function (currentPage, pageCount) {
            return { text: currentPage.toString() + ' of ' + pageCount.toString(), style: 'footerStyle' };
        },
        exporterPdfCustomFormatter: function (docDefinition) {
            docDefinition.styles.headerStyle = { fontSize: 22, bold: true };
            docDefinition.styles.footerStyle = { fontSize: 10, bold: true };
            return docDefinition;
        },
        exporterPdfOrientation: 'portrait',
        exporterPdfPageSize: 'LETTER',
        exporterPdfMaxGridWidth: 500,
        exporterCsvLinkElement: angular.element(document.querySelectorAll(".custom-csv-link-location")),
        onRegisterApi: function (gridApi) {
            $scope.gridApi = gridApi;
        }
    };






    /**
     * Redirect the browser to the URL given.
     * Used to download the image by passing a dataURL string
     */

});