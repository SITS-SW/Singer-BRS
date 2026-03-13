app.controller('BankMasterCtrl', function ($scope, $http, $window, $location, $ngConfirm, $interval, $timeout, $filter) {

    $scope.BankCode = "";
    $scope.BankName = "";
    $scope.BShortCode = "";
    $scope.BShortName = "";
    $scope.GLCode = "";
    $scope.AccountNo = "";
    $scope.Branch = "";
    $scope.Address = "";
    $scope.StartDate == ""
   
    $scope.CPName = "";
    $scope.CPTelephoneNo = "";
    $scope.cpEmail = "";
    $scope.Purpose = "";
    $scope.cPID = 0;

    $scope.SelectedMonth = null;
    $scope.SPOCRate = "";
    $scope.SMOTCRate = "";
    $scope.SPOTCRate = "";
    $scope.SHOCRate = "";
    $scope.SHOTCRate = "";
    $scope.SMOCRate = "";
    $scope.ImID = 0;

    $scope.ISACTIVE = true;
    $scope.ISHPACC = false;
    $scope.IsMax = true;
    $scope.Note = "";
    $scope.ID = 0;
   
    $scope.Submitted = false;
    $scope.AllBankMasterList = [];
    $scope.ContactPersonList = [];
    $scope.InterestFreeList = [];
    $scope.avildataList = [];
    var init = function () {
      
        $scope.GetAllBankMaster();
        $scope.GetMonthList();
    };
    

    $scope.GetAllBankMaster = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "BankMaster/GetAllBankMaster",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.AllBankMasterList = [];
            $scope.AllBankMasterList = response.data;
        });
        post.error(function (data, status) {
            $scope.Submitted = false;

        });

    }

    $scope.GetMonthList = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "BankMaster/GetMonthList",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.MonthList = [];
            $scope.MonthList = response.data;
        });
        post.error(function (data, status) {
            $scope.Submitted = false;
        });
    }


    $scope.SaveBankMaster = function () {

        var activestatus = "";
        if ($scope.ISACTIVE == true)
            activestatus = 1;
        else
            activestatus = 0;

        var hpStatus = "";
        if ($scope.ISHPACC == true)
            hpStatus = 1;
        else
            hpStatus = 0;
        $scope.Submitted = true;
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "BankMaster/SaveBankMaster",
            dataType: 'json',
            data: { ID: $scope.ID, BankCode: $scope.BankCode, BankName: $scope.BankName, BShortCode: $scope.BShortCode, BShortName: $scope.BShortName, GLCode: $scope.GLCode, AccountNo: $scope.AccountNo, Branch: $scope.Branch, Address: $scope.Address, Note: $scope.Note, IsActive: activestatus, IsHpAcc: hpStatus, CPList: $scope.ContactPersonList, INFEEList: $scope.InterestFreeList },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.Submitted = false;
            $scope.GetAllBankMaster();
            $scope.MSGAlert("",
                "Bank Detail Saved Successfully !",
                false,
                "green",
                "btn-green");

            $scope.ClearForm();
        });
        post.error(function (data, status) {

            $scope.Submitted = false;
            $scope.MSGAlert("",
                "Submit Failed !",
                false,
                "red",
                "btn-red");
        });

    }

    $scope.CheckNSaveBankMaster = function () {
        var activestatus = "";
        if ($scope.ISACTIVE == true)
            activestatus = 1;
        else
            activestatus = 0;
        $scope.Submitted = true;
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "BankMaster/CheckNSaveBankMaster",
            dataType: 'json',
            data: { ID: $scope.ID, BankCode: $scope.BankCode, GLCode: $scope.GLCode, IsActive: activestatus, AccNo: $scope.AccountNo},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.Submitted = false;
            if (response.data == "GLCodeDuplicate") {
                $scope.MSGAlert("",
                    "GL Code can not be Duplicated !",
                    false,
                    "red",
                    "btn-red");
            }
            if (response.data == "BankCodeDuplicate") {
                $scope.MSGAlert("",
                    "Bank Code can not be Duplicated !",
                    false,
                    "red",
                    "btn-red");
            }
            if (response.data == "AccNoDuplicate") {
                $scope.MSGAlert("",
                    "Account No can not be Duplicated !",
                    false,
                    "red",
                    "btn-red");
            }
            if (response.data == "") {
                $scope.SaveBankMaster();
            }
        });
        post.error(function (data, status) {

            $scope.Submitted = false;
            $scope.MSGAlert("",
                "Submit Failed !",
                false,
                "red",
                "btn-red");
        });

    }

    
    $scope.GetBankDetailById = function (x) {
        $scope.bankId = x;
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "BankMaster/GetBankDetailById",
            dataType: 'json',
            data: { BankId: $scope.bankId },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.ID = response.data.ID;
            $scope.BankCode = response.data.BANKCODE;
            $scope.BankName = response.data.NAME;
            $scope.BShortCode = response.data.BANKSHORTCODE;
            $scope.BShortName = response.data.SHORTNAME;
            $scope.GLCode = response.data.GLCODE;
            $scope.AccountNo = response.data.ACCOUNTNO;
            $scope.Branch = response.data.BRANCH;
            $scope.Address = response.data.ADDRESS;
            $scope.Note = response.data.NOTE;
            if (response.data.ISACTIVE == 1) $scope.ISACTIVE = true;
            else $scope.ISACTIVE = false;
            if (response.data.ISHPACC == 1) $scope.ISHPACC = true;
            else $scope.ISHPACC = false;
            $scope.Submitted = false;
            $scope.GetContactPersonList();
          
            
        });
        post.error(function (data, status) {
            $scope.Submitted = false;

        });

    }


    $scope.GetContactPersonList = function () {
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "BankMaster/GetContactPersonList",
            dataType: 'json',
            data: { BankId: $scope.bankId },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.ContactPersonList = [];
            $scope.ContactPersonList = response.data;
            $scope.GetInfeeList();
        });
        post.error(function (data, status) {
            $scope.Submitted = false;

        });

    }
    $scope.GetInfeeList = function () {
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "BankMaster/GetInfeeList",
            dataType: 'json',
            data: { BankId: $scope.bankId },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.InterestFreeList = [];
            $scope.InterestFreeList = response.data;
        });
        post.error(function (data, status) {
            $scope.Submitted = false;

        });

    }
    
    $scope.AddContactPerson = function () {
        $scope.ContactPersonList.push({ 'ID': $scope.cPID, 'done': false, 'NAME': $scope.CPName, 'done': false, 'TELEPHONENO': $scope.CPTelephoneNo, 'done': false, 'EMAIL': $scope.cpEmail, 'done': false, 'NOTE': $scope.Purpose, 'done': false })

        $scope.CPName = "";
        $scope.CPTelephoneNo = "";
        $scope.cpEmail = "";
        $scope.Purpose = "";
    }

     

       

    $scope.AddIntrestMonths = function () {

        if ($filter('filter')($scope.InterestFreeList, { INFREEMONTHS: $scope.SelectedMonth.MONTHS }).length != 0) {
            $scope.IsMax = true;

            $scope.avildataList = $filter('filter')($scope.InterestFreeList, { INFREEMONTHS: $scope.SelectedMonth.MONTHS });
            for (var i = 0; i < $scope.avildataList.length; i++) {
                var MaxDate = $scope.avildataList[i].STARTDATE;
                if (MaxDate >= $scope.StartDate) {
                    $scope.IsMax = false;
                }
            }
            if ($scope.IsMax == false) {
                $scope.MSGAlert("",
                    "Start Date is Invalid !",
                    false,
                    "red",
                    "btn-red");
            }
            else {
                var lstIndex = $scope.avildataList.length - 1;
                for (var x in $scope.InterestFreeList) {
                    if ($scope.InterestFreeList[x].INFREEMONTHS == $scope.SelectedMonth.MONTHS && $scope.InterestFreeList[x].ENDDATE == "9999-12-31") {
                        var newEdate = new Date($scope.StartDate);
                       
                        newEdate.setDate(newEdate.getDate() - 1);
                        var dateString = newEdate.toISOString().slice(0, 10);
                        $scope.InterestFreeList[x].ENDDATE = dateString;
                        break; 
                    }
                }
                var endDate = "9999-12-31";
                $scope.InterestFreeList.push({ 'ID': $scope.ImID, 'done': false, 'INFREEMONTHS': $scope.SelectedMonth.MONTHS, 'done': false, 'SPOCRATE': $scope.SPOCRate, 'done': false, 'SMOTCRATE': $scope.SMOTCRate, 'done': false, 'SPOTCRATE': $scope.SPOTCRate, 'done': false, 'SHOCRATE': $scope.SHOCRate, 'done': false, 'SHOTCRATE': $scope.SHOTCRate, 'done': false, 'SMOCRATE': $scope.SMOCRate, 'done': false, 'STARTDATE': $scope.StartDate, 'done': false, 'ENDDATE': endDate, 'done': false });
            }
           
        }
        else 
        {

             endDate = "9999-12-31";

            $scope.InterestFreeList.push({ 'ID': $scope.ImID, 'done': false, 'INFREEMONTHS': $scope.SelectedMonth.MONTHS, 'done': false, 'SPOCRATE': $scope.SPOCRate, 'done': false, 'SMOTCRATE': $scope.SMOTCRate, 'done': false, 'SPOTCRATE': $scope.SPOTCRate, 'done': false, 'SHOCRATE': $scope.SHOCRate, 'done': false, 'SHOTCRATE': $scope.SHOTCRate, 'done': false, 'SMOCRATE': $scope.SMOCRate, 'done': false, 'STARTDATE': $scope.StartDate, 'done': false, 'ENDDATE': endDate, 'done': false });
        }
        $scope.SelectedMonth = null;
        $scope.SPOCRate = "";
        $scope.SMOTCRate = "";
        $scope.SPOTCRate = "";
        $scope.SHOCRate = "";
        $scope.SHOTCRate = "";
        $scope.SMOCRate = "";
        $scope.StartDate = "";
        $scope.ImID = 0;

        
    }

    //$scope.AddIntrestMonths = function () {
    //    $scope.InterestFreeList.push({ 'ID': $scope.ImID, 'done': false, 'INFREEMONTHS': "GG", 'done': false, 'SPOCRATE': "GG", 'done': false, 'SMOTCRATE': "GG", 'done': false, 'SPOTCRATE': "GG", 'done': false, 'SHOCRATE': "GG", 'done': false, 'SHOTCRATE': "GG", 'done': false, 'SMOCRATE': "GG", 'done': false });


    //}


    

    $scope.ValidateAndAddCP = function () {

        switch ($scope.FormValidateAddCP()) {
            case 0:
                $scope.AddContactPerson();
                break;
            case 1:
                $scope.MSGAlert("",
                    "Please Enter Name !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 2:
                $scope.MSGAlert("",
                    "Please Enter Telephone No !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 3:
                $scope.MSGAlert("",
                    "Please Enter Email !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 4:
                $scope.MSGAlert("",
                    "Please Enter Purpose !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 5:
                $scope.MSGAlert("",
                    "Please Enter Valid Contact No !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 6:
                $scope.MSGAlert("",
                    "Please Enter Valid Email !",
                    false,
                    "red",
                    "btn-red");
                break;
        }
    }

    $scope.ValidateAndAddInterest = function () {

        switch ($scope.FormValidateAddMonths()) {
            case 0:
                $scope.AddIntrestMonths();
                break;
            case 1:
                $scope.MSGAlert("",
                    "Please Select Interest Free Months !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 2:
                $scope.MSGAlert("",
                    "Please Enter Singer Plus Own Card Rate !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 3:
                $scope.MSGAlert("",
                    "Please Enter Singer Plus Other Card Rate !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 4:
                $scope.MSGAlert("",
                    "Please Enter Singer Homes Own Card Rate !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 5:
                $scope.MSGAlert("",
                    "Please Enter Singer Homes Other Card Rate !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 6:
                $scope.MSGAlert("",
                    "Please Enter Singer Mega Own Card Rate !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 7:
                $scope.MSGAlert("",
                    "Please Enter Singer Mega Other Card Rate !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 8:
                $scope.MSGAlert("",
                    "Please Enter Valid Singer Plus Own Card Rate !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 9:
                $scope.MSGAlert("",
                    "Please Enter Valid Singer Plus Other Card Rate !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 10:
                $scope.MSGAlert("",
                    "Please Enter Valid Singer Homes Own Card Rate !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 11:
                $scope.MSGAlert("",
                    "Please Enter Valid Valid Singer Homes Other Card Rate !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 12:
                $scope.MSGAlert("",
                    "Please Enter Singer Valid Mega Own Card Rate !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 13:
                $scope.MSGAlert("",
                    "Please Enter Valid Singer Mega Other Card Rate !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 14:
                $scope.MSGAlert("",
                    "Please Enter Start Date !",
                    false,
                    "red",
                    "btn-red");
                break;
        }
    }

    $scope.FormValidateAddCP = function () {
        var mobileregexp = /^[\s()+-]*([0-9][\s()+-]*){6,20}$/;
        var emailregexp = /^[a-zA-Z0-9.!#$%&’*+/=?^_`{|}~-]+@[a-zA-Z0-9-]+(?:\.[a-zA-Z0-9-]+)*$/;
        if ($scope.CPName == "") {
            return 1;

        }
        if ($scope.CPTelephoneNo == "") {
            return 2;
        }
        if ($scope.cpEmail == "") {
            return 3;

        }
        if ($scope.Purpose == "") {
            return 4;
        }
        if (!mobileregexp.test($scope.CPTelephoneNo)) {
            return 5;
        }
        if ($scope.cpEmail !== "" && !emailregexp.test($scope.cpEmail)) {
            return 6;
        }
        return 0;
    }

  

    $scope.FormValidateAddMonths = function () {
        var Numeregexp = /-?[0-9]+/;
        if ($scope.SelectedMonth == null) {
            return 1;

        }
        if ($scope.SPOCRate == "") {
            return 2;
        }
        if ($scope.SPOTCRate == "") {
            return 3;

        }
        if ($scope.SHOCRate == "") {
            return 4;
        }
        if ($scope.SHOTCRate == "") {
            return 5;
        }
        if ($scope.SMOCRate == "") {
            return 6;

        }
        if ($scope.SMOTCRate == "") {
            return 7;
        }
        if (!Numeregexp.test($scope.SPOCRate)) {
            return 8;
        }
        if (!Numeregexp.test($scope.SPOTCRate)) {
            return 9;
        }
        if (!Numeregexp.test($scope.SHOCRate)) {
            return 10;
        }
        if (!Numeregexp.test($scope.SHOTCRate)) {
            return 11;
        }
        if (!Numeregexp.test($scope.SMOCRate)) {
            return 12;
        }
        if (!Numeregexp.test($scope.SMOTCRate)) {
            return 13;
        }
        if ($scope.StartDate == "")
        {
            return 14;
        }
       
        return 0;
    }


    $scope.RemoveContactPerson = function (index) {

        var person = $scope.ContactPersonList[index];
        if (person.ID==0) {
            $scope.ContactPersonList.splice(index, 1);
        }
        else {
            $scope.RemovePersonById(person.ID);
            $scope.ContactPersonList.splice(index, 1);
        }
        
        
    }


   

    $scope.RemoveInFeeMonth = function (index) {

        var InMonth = $scope.InterestFreeList[index];
        var inMonth = $scope.InterestFreeList[index].INFREEMONTHS;
        var stDt = $scope.InterestFreeList[index].STARTDATE;
        var newEdate = new Date(stDt);

        newEdate.setDate(newEdate.getDate() - 1);
        var dateString = newEdate.toISOString().slice(0, 10);
        for (var x in $scope.InterestFreeList) {
            if ($scope.InterestFreeList[x].INFREEMONTHS == inMonth && $scope.InterestFreeList[x].ENDDATE == dateString) {

                $scope.InterestFreeList[x].ENDDATE = "9999-12-31";
                break;
            }
        }
        if (InMonth.ID == 0) {
            $scope.InterestFreeList.splice(index, 1);
        }
        else {
            $scope.RemoveInFeeById(InMonth.ID);
            $scope.InterestFreeList.splice(index, 1);
        }
    }

    $scope.RemovePersonById = function (cpId) {
       
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "BankMaster/RemovePersonById",
            dataType: 'json',
            data: { CntcPId: cpId },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
           
        });
        post.error(function (data, status) {
            $scope.Submitted = false;

        });

    }

    $scope.RemoveInFeeById = function (InfeeId) {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "BankMaster/RemoveInFeeById",
            dataType: 'json',
            data: { INNFEID: InfeeId },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
        });
        post.error(function (data, status) {
            $scope.Submitted = false;

        });

    }

    


    //$scope.SelectInFeeMonth = function (index) {

    //    var InFeeMonth = $scope.InterestFreeList[index];
    //    var selectMonth = $filter('filter')($scope.MonthList, { MONTHS: InFeeMonth.INFREEMONTHS });
        
    //    $scope.SelectedMonth = selectMonth[0];
    //    $scope.SPOCRate = InFeeMonth.SPOCRATE;
    //    $scope.SMOTCRate = InFeeMonth.SMOTCRATE;
    //    $scope.SPOTCRate = InFeeMonth.SPOTCRATE;
    //    $scope.SHOCRate = InFeeMonth.SHOCRATE;
    //    $scope.SHOTCRate = InFeeMonth.SHOTCRATE;
    //    $scope.SMOCRate = InFeeMonth.SMOCRATE;
    //    $scope.ImID = InFeeMonth.ID;

    //}

  

    $scope.ClearForm = function () {
        $scope.BankCode = "";
        $scope.BankName = "";
        $scope.BShortCode = "";
        $scope.BShortName = "";
        $scope.GLCode = "";
        $scope.AccountNo = "";
        $scope.Branch = "";
        $scope.Address = "";
        $scope.ISACTIVE = true;
        $scope.Note = "";
        $scope.ID = 0;
        $scope.cPID = 0;
        $scope.Submitted = false;
        $scope.CPName = "";
        $scope.CPTelephoneNo = "";
        $scope.cpEmail = "";
        $scope.Purpose = "";
        $scope.ContactPersonList = [];
        $scope.SelectedMonth = null;
        $scope.SPOCRate = "";
        $scope.SMOTCRate = "";
        $scope.SPOTCRate = "";
        $scope.SHOCRate = "";
        $scope.SHOTCRate = "";
        $scope.SMOCRate = "";
        $scope.ImID = 0;
        $scope.InterestFreeList = [];
    }
    $scope.ValidateAndSaveBankMaster = function () {

        switch ($scope.FormValidateBankMaster()) {
            case 0:
                $scope.CheckNSaveBankMaster();
                break;
            case 1:
                $scope.MSGAlert("",
                    "Please Enter Code !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 2:
                $scope.MSGAlert("",
                    "Please Enter Name !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 3:
                $scope.MSGAlert("",
                    "Please Enter Short Code !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 4:
                $scope.MSGAlert("",
                    "Please Enter Short Name !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 5:
                $scope.MSGAlert("",
                    "Please Enter GL Code !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 6:
                $scope.MSGAlert("",
                    "Please Enter Account No !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 7:
                $scope.MSGAlert("",
                    "Please Enter Branch !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 8:
                $scope.MSGAlert("",
                    "Please Enter Address !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 9:
                $scope.MSGAlert("",
                    "Please Add Contact Person(s) !",
                    false,
                    "red",
                    "btn-red");
                break;
        }
    }

    $scope.FormValidateBankMaster = function () {
        if ($scope.BankCode == "") {
            return 1;

        }
        if ($scope.BankName == "") {
            return 2;
        }
        if ($scope.BShortCode == "") {
            return 3;

        }
        if ($scope.BShortName == "") {
            return 4;
        }
        if ($scope.GLCode == "") {
            return 5;

        }
        if ($scope.AccountNo == "") {
            return 6;
        }
        if ($scope.Branch == "") {
            return 7;

        }
        if ($scope.Address == "") {
            return 8;
        }
        if ($scope.ContactPersonList.length === 0) {
            return 9;

        }
        return 0;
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

    init();
});