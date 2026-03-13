app.controller('BranchHierachy', function ($scope, $http, $window, $ngConfirm, $location, $interval, $timeout, $filter) {
    $scope.address = "";
    $scope.tp1 = "";
    $scope.tp2 = "";
    $scope.email = "";
    $scope.manager = "";

    $scope.Bdmtp1 = "";
    $scope.Bdmtp2 = "";
    $scope.Bdmmail = "";
    $scope.Bdmanager = "";

    $scope.Amtp1 = "";
    $scope.Amtp2 = "";
    $scope.Amemail = "";
    $scope.Ammanager = "";

    $scope.Dmtp1 = "";
    $scope.Dmtp2 = "";
    $scope.Dmemail = "";
    $scope.Dmmanager = "";

    $scope.remark = "";
    $scope.IsChequeAcc = false;
    $scope.IsActive = false;
    $scope.Id = 0;//branch id
    $scope.Submitted = false;
    $scope.ChannelId = 0;
    $scope.AreaId = 0;
    $scope.DistrictId = 0;
    $scope.UsersList = [];

    $scope.HierachyList = []; 
    $scope.Hierachy = [];
    $scope.init = function () {
        $scope.GetBranchHierachyList();
        //$scope.CheckPermissions();
    }

    $scope.CheckPermissions = function () {
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "CompanyHierachy/Permission",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            var permission = response.data;
            if (permission == false) {
                $('#SaveBtn').prop('disabled', true);
                $('#EditBtn').prop('disabled', true);
                $('#remark').prop('disabled', true);
                $('#IsChequeAcc').prop('disabled', true);
                $('#IsActive').prop('disabled', true);

            }
        });
        post.error(function (data, status) {
            $scope.submitted = false;

        });
    };

    $scope.DataList = function (data) {
        console.log("test3", data)
        $scope.Hierachy = d3.nest()
            .key(function (d) { return d.TBL_COMPANYMASTER.NAME; }).sortKeys(d3.ascending)//COMPANY_ID
            .key(function (d) { return d.TBL_CHANNEL.CHANNEL_NAME; }).sortKeys(d3.ascending)//CHANNEL_ID
            .key(function (d) { return d.TBL_AREAMASTER.NAME; }).sortKeys(d3.ascending)//AREA_ID
            .key(function (d) { return d.TBL_DISTRICTMASTER.NAME; }).sortKeys(d3.ascending)//DISTRICT_ID
            .key(function (d) { return d.NAME; }).sortKeys(d3.ascending)//BRANCH_NAME
            //.rollup(function (leaves) { return leaves.length - 1; })

            .entries(data);

        console.log("test4", $scope.Hierachy)

        $('#default-tree').treeview({
            // expanded to 2 levels
            levels: 2,
            data: $scope.Hierachy
            }).on('nodeSelected', function (event, data) {
                console.log("tree", data);
                if (data !== null) { // Are we clicking a File?
                    //alert("Clicked a File. Data: " + data.text)
                    $scope.Id = data.nodes[0].ID;
                    $scope.address = data.nodes[0].ADDRESS;
                    $scope.tp1 = data.nodes[0].TELEPHONE1;
                    $scope.tp2 = data.nodes[0].TELEPHONE2;
                    $scope.email = data.nodes[0].BRANCHMEMAIL;
                    $scope.manager = data.nodes[0].MANAGERID;
                    $scope.remark = data.nodes[0].NOTE;
                    $scope.IsChequeAcc = data.nodes[0].ISCHECKACCEPTANCE;
                    $scope.IsActive = data.nodes[0].ISACTIVE;
                    $scope.Bdmtp1 = data.nodes[0].BDMCONTACT1;
                    $scope.Bdmtp2 = data.nodes[0].BDMCONTACT2;
                    $scope.Bdmmail = data.nodes[0].BDMEMAIL;
                    $scope.Bdmanager = data.nodes[0].BDMID;

                    $scope.Amtp1 = data.nodes[0].AMCONTACT1;
                    $scope.Amtp2 = data.nodes[0].AMCONTACT2;
                    $scope.Amemail = data.nodes[0].AREAMEMAIL;
                    $scope.Ammanager = data.nodes[0].AMID;

                    $scope.Dmtp1 = data.nodes[0].DMCONTACT1;
                    $scope.Dmtp2 = data.nodes[0].DMCONTACT2;
                    $scope.Dmemail = data.nodes[0].DISTRICTMEMAIL;
                    $scope.Dmmanager = data.nodes[0].DMID;
                    $scope.ChannelId = data.nodes[0].CHANELID;
                    $scope.AreaId = data.nodes[0].AREA_ID;
                    $scope.DistrictId = data.nodes[0].DISTRICTID;

                    //$scope.GetAssignedUsersList(data.text);
                    document.getElementById("visible").click();
                    //alert("Clicked a File. Data: " + $scope.address)
                }
                else
                    if (data.nodeLevel == 1) { // We're clicking a folder.
                        alert("Clicked a folder. Would like to somehow alert a list of all child node text values.")
                    }
                });       
        
    }

    $scope.GetAssignedUsersList = function (x) {
        $scope.text = x;
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "CompanyHierachy/AssignedUsersList",
            dataType: 'json',
            data: { text: $scope.text},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.UsersList = response.data;
        });
        post.error(function (data, status) {
            $scope.submitted = false;

        });
    }


    $scope.GetBranchHierachyList = function () {
 
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "CompanyHierachy/BranchMasterList",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.HierachyList = response.data; 
            $scope.DataList($scope.HierachyList);
            $('#loading').hide();
        });
        post.error(function (data, status) {
            $scope.submitted = false;

        });
    }

    $scope.Save = function () {

        $scope.Submitted = true;
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "CompanyHierachy/UpdateBranch",
            dataType: 'json',
            data: { id: $scope.Id, Address: $scope.address, telephone1: $scope.tp1, telephone2: $scope.tp2, email: $scope.email, manger: $scope.manager, remarks: $scope.remark },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            //save success msg
            $scope.Submitted = false;

            $scope.GetBranchHierachyList();
            //$scope.GetAssignedUsersList();

            $scope.MSGAlert("",
                "Branch Details Saved Successfully !",
                false,
                "green",
                "btn-green");

            $scope.ClearForm();
        });
        post.error(function (data, status) {
            $scope.submitted = false;
            $scope.MSGAlert("",
                "Submit Failed !",
                false,
                "red",
                "btn-red");

        });
    }

    $scope.SearchValidate = function () {
        if ($scope.Id === 0) {
            return 1;
        }        

        return 0;
    }

    $scope.ValidatAndSearch = function () {

        switch ($scope.SearchValidate()) {
            case 0:
                $scope.Save();
                break;
            case 1:
                $scope.MSGAlert("",
                    "Please Select a Branch Node !",
                    false,
                    "red",
                    "btn-red");
                break;          

        }
    }

    $scope.ClearForm = function () {
        $scope.address = "";
        $scope.tp1 = "";
        $scope.tp2 = "";
        $scope.email = "";
        $scope.manager = "";
        $scope.remark = "";
        $scope.IsChequeAcc = false;
        $scope.IsActive = false;
        $scope.Id = 0;
      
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
        
});
