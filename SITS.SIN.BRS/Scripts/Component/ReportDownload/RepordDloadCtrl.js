app.controller('RepordDloadCtrl', function ($scope, $http, $window, $location, $ngConfirm, $interval, $timeout, $filter) {
    $scope.names = [];
    $scope.fromDate = "";
    $scope.toDate = "";
    $scope.SelectedBank = null;
    $scope.SelectedYear = null;
    $scope.SelectedMonth = null;
    $scope.listbankAccount = [];
    $scope.timePeriod = [];
    $scope.Submitted = false;

    $scope.init = function (id) {
      
        $scope.GetBankMasterList();
    }
    

    $scope.loadYear = function (year) {
        if (year == 2018)
            $scope.SelectedYear = $scope.YearList[0];
        else if (year == 2019)
            $scope.SelectedYear = $scope.YearList[1];
        else if (year == 2020)
            $scope.SelectedYear = $scope.YearList[2];
        else if (year == 2021)
            $scope.SelectedYear = $scope.YearList[3];
        else if (year == 2022)
            $scope.SelectedYear = $scope.YearList[4];
        else if (year == 2023)
            $scope.SelectedYear = $scope.YearList[5];
        else if (year == 2024)
            $scope.SelectedYear = $scope.YearList[6];
        else if (year == 2025)
            $scope.SelectedYear = $scope.YearList[7];
         else if (year == 2026)
            $scope.SelectedYear = $scope.YearList[8];
    }

    $scope.loadMonth = function (month) {
        if (month == 1)
            $scope.SelectedMonth = $scope.MonthList[0];
        else if (month == 2)
            $scope.SelectedMonth = $scope.MonthList[1];
        else if (month == 3)
            $scope.SelectedMonth = $scope.MonthList[2];
        else if (month == 4)
            $scope.SelectedMonth = $scope.MonthList[3];
        else if (month == 5)
            $scope.SelectedMonth = $scope.MonthList[4];
        else if (month == 6)
            $scope.SelectedMonth = $scope.MonthList[5];
        else if (month == 7)
            $scope.SelectedMonth = $scope.MonthList[6];
        else if (month == 8)
            $scope.SelectedMonth = $scope.MonthList[7];
        else if (month == 9)
            $scope.SelectedMonth = $scope.MonthList[8];
        else if (month == 10)
            $scope.SelectedMonth = $scope.MonthList[9];
        else if (month == 11)
            $scope.SelectedMonth = $scope.MonthList[10];
        else if (month == 12)
            $scope.SelectedMonth = $scope.MonthList[11];

    }

    $scope.YearList = [{ Id: 0, Value: 2018 }, { Id: 1, Value: 2019 }, { Id: 2, Value: 2020 }, { Id: 3, Value: 2021 }, { Id: 4, Value: 2022 }, { Id: 5, Value: 2023 }, { Id: 6, Value: 2024 },{ Id: 7, Value: 2025 },{ Id: 8, Value: 2026 }]

    $scope.MonthList = [{ Name: "JANUARY", Value: 1 }, { Name: "FEBRUARY", Value: 2 }, { Name: "MARCH", Value: 3 }, { Name: "APRIL", Value: 4 }, { Name: "MAY", Value: 5 }, { Name: "JUNE", Value: 6 }, { Name: "JULY", Value: 7 }, { Name: "AUGUEST", Value: 8 }, { Name: "SEPTEMBER", Value: 9 }, { Name: "OCTOBER", Value: 10 }, { Name: "NOVEMBER", Value: 11 }, { Name: "DECEMBER", Value: 12 }]

   

        $scope.GetBankMasterList = function () {

            var post = $http({
                method: "POST",
                url: WebApiBaseUri + "Report/GetBankMasterList",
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

    $scope.ValidateNdloadRpt = function () {
        if ($scope.SelectedYear == null) {
            $scope.MSGAlert("",
                "Please Select a Year !",
                false,
                "red",
                "btn-red");
        }
        else if ($scope.SelectedMonth == null) {
            $scope.MSGAlert("",
                "Please Select a Month !",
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
            var post = $http({
                method: "POST",
                url: WebApiBaseUri + "ReportDownload/DownloadReport",
                dataType: 'json',
                data: { Year: $scope.SelectedYear.Value, Month: $scope.SelectedMonth.Value, Bank: $scope.SelectedBank.ID },
                headers: { "Content-Type": "application/json" },
                responseType: 'arraybuffer'
            });
            post.then(function (response) {
                var blob = new Blob([response.data], { type: 'application/zip' });
                var url = URL.createObjectURL(blob);
                var a = document.createElement('a');
                var fileName = 'GeneratedReports.zip'; // Default file name
                var contentDisposition = response.headers('content-disposition');
                if (contentDisposition && contentDisposition.indexOf('attachment') !== -1) {
                    var fileNameRegex = /filename[^;=\n]*=((['"]).*?\2|[^;\n]*)/;
                    var matches = fileNameRegex.exec(contentDisposition);
                    if (matches != null && matches[1]) {
                        fileName = matches[1].replace(/['"]/g, '');
                    }
                }

                a.href = url;
                a.download = fileName;
                a.style.display = 'none';
                document.body.appendChild(a);
                a.click();
                document.body.removeChild(a);

                // Once the file is downloaded, set loading to false
                $scope.loading = false;

                // Revoke the URL object
                URL.revokeObjectURL(url);
                $scope.Submitted = false;
            });
            post.error(function (data, status) {
                $scope.Submitted = false;

            });
        }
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

    $scope.init();

});