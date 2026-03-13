app.controller('DepositConfirmationCtrl', function ($scope, $http, $window, $location, $ngConfirm, $interval, $timeout, $filter) {

    $scope.DepositsListItems = [];
    $scope.DepositItem = [];
    $scope.paymentModeList = [];
    $scope.MsBsLsit = [];
    $scope.addedApprovedList = [];
    $scope.paymentType = null;
    $scope.modalImage = null;
    $scope.StatusType = null;
    $scope.fromDate = null;
    $scope.toDate = null;
    $scope.submitted = false;
    $scope.msUp = false;
    $scope.bsUp = false;
    $scope.brsrecordId = null;
    $scope.statusList = [
        { id: 1, name: 'All' },
        { id: 0, name: 'Pending' },
        { id: 50, name: 'Rejected' },
        { id: 100, name: 'Approved' },
        // Add more currencies as needed
    ];
    


    $scope.init = function () {
        $scope.GetPaymentModeList();
    };

    $scope.ClearForm = function () {
        $scope.GetPaymentModeList();
        $scope.fromDate = "";
        $scope.toDate = "";
        $scope.paymentType = null;
        $scope.StatusType = null;
    }

    $scope.GetPaymentModeList = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "DepositConfirmation/GetPaymentModeList",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.paymentModeList = response.data;
        });
        post.error(function (data, status) {
            $scope.submitted = false;

        });

    }
    $scope.GetDepositList = function () {

        // Input validations
        if ($scope.paymentType == null) {
            $scope.MSGAlert("",
                "Please Select any Payment Mode !",
                false,
                "red",
                "btn-red");
            return; // Stop further execution if validation fails
        }

        if ($scope.StatusType == null) {
            $scope.MSGAlert("",
                "Please Select any Deposit status !",
                false,
                "red",
                "btn-red");
            return; // Stop further execution if validation fails
        }

        if ($scope.fromDate == null) {
            $scope.MSGAlert("",
                "Please Select from date !",
                false,
                "red",
                "btn-red");
            return; // Stop further execution if validation fails
        }

        if ($scope.toDate == null) {
            $scope.MSGAlert("",
                "Please Select to date !",
                false,
                "red",
                "btn-red");
            return; // Stop further execution if validation fails
        }
        $scope.submitted = true;
        $scope.DepositsListItems = [];
        // Send POST request
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "DepositConfirmation/GetDepositsList",
            dataType: 'json',
            data: {
                paymentType: $scope.paymentType.ID,
                status: $scope.StatusType.id,
                fromDate: $scope.fromDate,
                toDate: $scope.toDate
            },
            headers: { "Content-Type": "application/json" }
        });

        // Handling the response
        post.then(function (response) {
            if (response.data && response.data.length > 0) {
                $scope.DepositsListItems = [];
                $scope.DepositsListItems = response.data;
                $scope.submitted = false;
            } else {
                $scope.MSGAlert("",
                    "No Data Found!",
                    false,
                    "red",
                    "btn-red");
                $scope.submitted = false;
            }
        }, function (error) {
            // This handles errors from the $http request
            console.error("Error occurred while fetching deposit list:", error);
            $scope.MSGAlert("",
                "An error occurred while fetching data. Please try again later.",
                false,
                "red",
                "btn-red");
            $scope.submitted = false;
        });
    };
    $scope.GetMsBsList = function (id, paymentType, date, amount, status,bankId) {
        if (status != 0) {
            $scope.MSGAlert("",
                "Please approve only Pending Request.",
                false,
                "red",
                "btn-red");

            return;
        };
        $scope.brsrecordId = id;
        $scope.submitted = true;
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "DepositConfirmation/GetMsBsList",
            dataType: 'json',
            data: {
                paymentType: paymentType,
                date: date,
                amount: amount,
                bankId:bankId
            },
            headers: { "Content-Type": "application/json" }
        });
        // Handling the response
        $scope.MsBsLsit = [];
        post.then(function (response) {
            if (response.data && response.data.length > 0) {
                $scope.MsBsLsit = response.data;
                $scope.submitted = false;
                if (paymentType == 1) {
                    $("#MsModel").modal('show');
                } else {
                    $("#BsModel").modal('show');
                }
            } else {
                $scope.MSGAlert("",
                    "No Data Found!",
                    false,
                    "red",
                    "btn-red");
                $scope.submitted = false;
            }
        }, function (error) {
            // This handles errors from the $http request
            console.error("Error occurred while fetching deposit list:", error);
            $scope.MSGAlert("",
                "An error occurred while fetching data. Please try again later.",
                false,
                "red",
                "btn-red");
            $scope.submitted = false;
        });
    }

    $scope.ViewImageDeposit = function (filename) {
        $scope.submitted = true;
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "DepositConfirmation/GetImage",
            dataType: 'json',
            data: {
                filename: filename,
            },
            headers: { "Content-Type": "application/json" }
        });

        post.then(function (response) {
            if (response.data && response.data.length > 0) {
                var imagePath = response.data; // Image path returned from the API
                $scope.modalImage = imagePath;  // Assign the image path to modalImage scope variable
                $('#ImageView').modal('show');  // Show the modal after image path is set
            } else {
                $scope.MSGAlert("",
                    "No Image Found!",
                    false,
                    "red",
                    "btn-red");
                $scope.submitted = false;
            }
        }, function (error) {
            $scope.MSGAlert("",
                "An error occurred while fetching data. Please try again later.",
                false,
                "red",
                "btn-red");
            $scope.submitted = false;
        });
        $scope.submitted = false;
    };





   
    $scope.AddApproveList = function (item,type) {
        $scope.addedApprovedList = [];
        $scope.bsUp = false;
        $scope.msUp = false;
        $scope.addedApprovedList.push(item);
        if (type == 1) {
            $scope.msUp = true;
            $("#MsModel").modal('hide');
          
           
        } else {
            $scope.bsUp = true;
            $("#BsModel").modal('hide');
        }

    }

    $scope.ViewDeposit = function (item) {
        $scope.DepositItem.push(item);
        $("#DepositInfoModel").modal('show');
    }
    $scope.CancelDeposit = function () {
        $scope.DepositItem = [];
        $("#DepositInfoModel").modal('hide');
    }
    $scope.ApproveDeposit = function (id,type) {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "DepositConfirmation/ApproveDeposit",
            dataType: 'json',
            data: {
                Id: id,
                brsRecordId: $scope.brsrecordId,
                type: type
            },
            headers: {
                "Content-Type": "application/json"
            }
        });
        post.then(function (response) {

            var result = response.data;

            if (result === "Success") {
                // Show the modal
                $scope.MSGAlert("",
                    "Deposit Approved Successfully.",
                    false,
                    "green",
                    "btn-green");
                $scope.bsUp = false;
                $scope.msUp = false;
                $scope.submitted = true;
                $scope.DepositsListItems = [];
                // Send POST request
                var post = $http({
                    method: "POST",
                    url: WebApiBaseUri + "DepositConfirmation/GetDepositsList",
                    dataType: 'json',
                    data: {
                        paymentType: $scope.paymentType.ID,
                        status: $scope.StatusType.id,
                        fromDate: $scope.fromDate,
                        toDate: $scope.toDate
                    },
                    headers: { "Content-Type": "application/json" }
                });

                // Handling the response
                post.then(function (response) {
                    if (response.data && response.data.length > 0) {
                        $scope.DepositsListItems = response.data;
                        $scope.submitted = false;
                    } else {

                    }
                }, function (error) {
                    // This handles errors from the $http request
                    console.error("Error occurred while fetching deposit list:", error);
                    $scope.MSGAlert("",
                        "An error occurred while fetching data. Please try again later.",
                        false,
                        "red",
                        "btn-red");
                    $scope.submitted = false;
                });
                $scope.submitted = false;
            } else {

                // Show the modal
                $scope.MSGAlert("",
                    "Failed to Approve deposit.",
                    false,
                    "red",
                    "btn-red");
            }
        });
    }

    $scope.RejectDeposit = function (id) {
        // Show the custom alert/modal for entering a remark
        $ngConfirm({
            title: 'Enter Remark',
            icon: 'fa fa-info-circle',
            theme: 'material',
            content: '<div><label for="remark">Remark:</label>' +
                '<input type="text" id="remark" class="form-control" />' +
                '<span id="remarkError" style="color: red; display: none;">Remark is required!</span>' +
                '</div>',
            animation: 'RotateXR',
            type: 'green', // You can change this to the type of alert you want
            closeAnimation: 'scale',
            buttons: {
                Cancel: {
                    btnClass: 'btn-red',
                    action: function () {
                        return true; // Cancel the action, do nothing
                    }
                },
                OK: {
                    btnClass: 'btn-green',
                    action: function () {
                        // Get the remark entered by the user
                        var remark = $('#remark').val().trim();

                        // Validate if the remark is empty
                        if (remark === "") {
                            // Show the error message below the input
                            $('#remarkError').show();
                            return false; // Prevent the action if remark is empty
                        }

                        // If remark is provided, make the API call
                        var post = $http({
                            method: "POST",
                            url: WebApiBaseUri + "DepositConfirmation/RejectDeposit",
                            dataType: 'json',
                            data: {
                                Id: id,
                                Remark: remark
                            },
                            headers: {
                                "Content-Type": "application/json"
                            }
                        });

                        post.then(function (response) {

                            var result = response.data;

                            if (result === "Success") {
                                // Show the modal
                                $scope.MSGAlert("",
                                    "Deposit Rejected Successfully.",
                                    false,
                                    "green",
                                    "btn-green");
                                $scope.submitted = true;
                                $scope.DepositsListItems = [];
                                // Send POST request
                                var post = $http({
                                    method: "POST",
                                    url: WebApiBaseUri + "DepositConfirmation/GetDepositsList",
                                    dataType: 'json',
                                    data: {
                                        paymentType: $scope.paymentType.ID,
                                        status: $scope.StatusType.id,
                                        fromDate: $scope.fromDate,
                                        toDate: $scope.toDate
                                    },
                                    headers: { "Content-Type": "application/json" }
                                });

                                // Handling the response
                                post.then(function (response) {
                                    if (response.data && response.data.length > 0) {
                                        $scope.DepositsListItems = response.data;
                                        $scope.submitted = false;
                                    } else {

                                    }
                                }, function (error) {
                                    // This handles errors from the $http request
                                    console.error("Error occurred while fetching deposit list:", error);
                                    $scope.MSGAlert("",
                                        "An error occurred while fetching data. Please try again later.",
                                        false,
                                        "red",
                                        "btn-red");
                                    $scope.submitted = false;
                                });
                                $scope.submitted = false;
                            } else {

                                // Show the modal
                                $scope.MSGAlert("",
                                    "Failed to Rreject deposit.",
                                    false,
                                    "red",
                                    "btn-red");
                            }
                        });
                        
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