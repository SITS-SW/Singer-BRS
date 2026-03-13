app.controller('SendToBankBatchCtrl', function ($scope, $http, $window, $location, $ngConfirm, $interval, $timeout, $filter) {


    $scope.Submitted = false;
    $scope.SelectedMode = null;
    $scope.ModeList = [{ id: 1, type: "Send to Bank" }, { id: 2, type: "HO Deposit Cheque" }, { id: 3, type: "Issue Cheque" }];
    $scope.DocumentNo = "";
    $scope.SelectedAccount = null;
    $scope.ExportList = [];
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


        $scope.SelectedBank = null;
        $scope.EndDate = "";
        $scope.TransactionList = [];
        $scope.SelectedMode = null;
        $scope.Remarks = "";
        $scope.FilterdTransList = [];
        $scope.FilteredColumnList = [];
    }


   
    $scope.EndDateChange = function () {
        $scope.TransactionList = [];
        $scope.Remarks = "";
        $scope.FilterdTransList = [];
        $scope.FilteredColumnList = [];
    }
    $scope.ClearAllButtonClicked = function () {
        $scope.SelectedBank = null;
        $scope.EndDate = "";
        $scope.TransactionList = [];
        $scope.SelectedMode = null;
        $scope.Remarks = "";
        $scope.FilterdTransList = [];
        $scope.FilteredColumnList = [];

    }



    $scope.SelectedModeChange = function (id) {
        $scope.TransactionList = [];
        $scope.Remarks = "";
        $scope.FilterdTransList = [];
        $scope.FilteredColumnList = [];
        $scope.GetLastCretatedDate(id);
    }

    $scope.BankChange = function () {
        $scope.TransactionList = [];
        $scope.Remarks = "";
        $scope.FilterdTransList = [];
        $scope.FilteredColumnList = [];
    }



  
   




    $scope.GetActiveBankMaster = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "SendToBankBatch/GetActiveBankMaster",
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
            url: WebApiBaseUri + "SendToBankBatch/GetLastCretatedDate",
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




    $scope.ValidateAndSearch = function () {


        if ($scope.EndDate == "") {
            $scope.MSGAlert("",
                "Please Enter Date !",
                false,
                "red",
                "btn-red");
        }
        else if ($scope.SelectedMode == null) {
            $scope.MSGAlert("",
                "Please Select a Batch Type !",
                false,
                "red",
                "btn-red");
        }
        else if ($scope.SelectedBank == null) {
            $scope.MSGAlert("",
                "Please Select a Bank !",
                false,
                "red",
                "btn-red");
        }

        else {


            $scope.Submitted = true;
            $scope.ProcessShow = true;


            var post = $http({
                method: "POST",
                url: WebApiBaseUri + "SendToBankBatch/RetrieveTransActions",
                dataType: 'json',
                data: { ModeId: $scope.SelectedMode.id, BankId: $scope.SelectedBank.ID, EndDate: $scope.EndDate },
                headers: { "Content-Type": "application/json" }
            });
            post.then(function (response) {
                $scope.Submitted = false;
                $scope.ProcessShow = false;
                $scope.Submitted = false;
                var tot = 0;
                $scope.TransactionList = [];
                $scope.TransactionList = response.data;
                if ($scope.TransactionList.length > 0) {

                }
                else {
                    $scope.MSGAlert("",
                        "No Data Found !",
                        false,
                        "red",
                        "btn-red");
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



    $scope.ChangIsSelected = function (selectAll) {
        if (selectAll) {
            $scope.TransactionList.forEach(function (entry) {
                entry.IsSelected = true;
            });
        }
        else {
            $scope.TransactionList.forEach(function (entry) {
                entry.IsSelected = false;
            });
        }

    }


    $scope.ValidateAndProcess = function () {


        $scope.FilterdTransList = $filter('filter')($scope.TransactionList, { IsSelected: true });
        $scope.FilteredColumnList = [];

        $scope.FilterdTransList.forEach(function (entry) {
            $scope.FilteredColumnList.push({ ItemId: entry.ID });
        });
        if ($scope.FilterdTransList.length < 1) {
            $scope.MSGAlert("",
                "Please Select Transaction(s) to Process !",
                false,
                "red",
                "btn-red");

        }
        else if ($scope.Remarks == "") {

            $scope.MSGAlert("",
                "Please Enter Note !",
                false,
                "red",
                "btn-red");
        }
        else {
            $scope.ProcessTransActions();
        }

    }

    $scope.ProcessTransActions = function () {
        $scope.Submitted = true;
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "SendToBankBatch/ProcessTransActions",
            dataType: 'json',
            data: { FiteredIdList: $scope.FilteredColumnList, ModeId: $scope.SelectedMode.id, BankId: $scope.SelectedBank.ID, EndDate: $scope.EndDate, Remarks: $scope.Remarks},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.Submitted = false;
            $scope.Remarks = "";
            if (response.data.length > 0) {
                $scope.ExportList = response.data;
                $scope.BatchExportDetailOptions = {
                    columnDefs: [{ field: 'TransactionDate', width: '200' },
                    { field: 'DocumentNo', width: '250' },
                    { field: 'Amount', width: '250' },
                    { field: 'Bank', width: '250' },
                    { field: 'Remark', width: '250' },
                    { field: 'BatchNo', width: '250' }
                    ],
                    enableGridMenu: true,
                    enableSelectAll: true,
                    enableColumnResize: true,
                    exporterCsvFilename: 'Batch Reference' + $scope.BatchID+'.csv',
                    exporterPdfDefaultStyle: { fontSize: 10 },
                    exporterPdfTableStyle: { margin: [30, 30, 30, 30] },
                    exporterPdfTableHeaderStyle: { fontSize: 12, bold: true, italics: true, color: 'black' },
                    exporterPdfHeader: { text: "Batch Reference" + $scope.BatchID, style: 'headerStyle' },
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
                
                $scope.BatchExportDetailOptions.data = $scope.ExportList;
                $("#BatchExportModel").modal('show');
            }
            else {
                $scope.MSGAlert("",
                    "Submit Failed!",
                    false,
                    "red",
                    "btn-red");
            }
            $scope.SelectedBank = null;
            $scope.EndDate = "";
            $scope.TransactionList = [];
            $scope.SelectedMode = null;
            $scope.Remarks = "";
            $scope.FilterdTransList = [];
            $scope.FilteredColumnList = [];

        });
        post.error(function (data, status) {
            $scope.Submitted = false;
            $scope.MSGAlert("",
                "Process Unsuccessfull !",
                false,
                "red",
                "btn-red");
        });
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
        columnDefs: [{ field: 'TransactionDate', width: '200' },
            { field: 'DocumentNo', width: '250' },
            { field: 'Amount', width: '250' },
            { field: 'Bank', width: '250' },
            { field: 'Remark', width: '250' },
            { field: 'BatchNo', width: '250' }
        ],
        enableGridMenu: true,
        enableSelectAll: true,
        exporterCsvFilename: 'Batch Reference' + $scope.BatchID+'.csv',
        exporterPdfDefaultStyle: { fontSize: 10 },
        exporterPdfTableStyle: { margin: [30, 30, 30, 30] },
        exporterPdfTableHeaderStyle: { fontSize: 12, bold: true, italics: true, color: 'black' },
        exporterPdfHeader: { text: "Batch kas Reference" + $scope.BatchID, style: 'headerStyle' },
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



    init();


    /**
     * Redirect the browser to the URL given.
     * Used to download the image by passing a dataURL string
     */

});