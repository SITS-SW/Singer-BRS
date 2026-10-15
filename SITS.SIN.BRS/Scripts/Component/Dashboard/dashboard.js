app.controller('dashboardCtrl', function ($scope, $http) {
    $scope.fromdate = "";
    $scope.todate = "";
    $scope.SelectedBank = null;
    $scope.Comment = "";

    $scope.lastBankStatementList = [];
    $scope.lastMechStatementList = [];
    $scope.modeWiseTranDetailList = [];
    $scope.modeWiseUnreconciledTranDetailList = [];
    $scope.tranAgingList = "";
    $scope.dnrDnrCcUpList = [];
    $scope.noOfTransaction = [];
    $scope.bankWiseTransactions = [];
    $scope.lastFreezeList = [];
    $scope.lastFreezeList2 = [];
    $scope.underremitanceList = [];
    $scope.pendingToReconcileList = [];
    $scope.lineChart1 = [];
    $scope.ccOfflineList = [];
    $scope.transactionBookingList = [];
    $scope.transactionReserveList = [];
    $scope.transactionToTotalTran = [];

    $scope.SelectPaymentMode = null;
    $scope.listPaymentMode = [];

    $scope.BsVsMs = [];

    $scope.selected = false; 

    // Function to get data for all selected items
    $scope.selectAll = function (collection) {

        // if there are no items in the 'selected' array, 
        // push all elements to 'selected'
        if ($scope.selected.length === 0) {

            angular.forEach(collection, function (val) {

                $scope.selected.push(val.id);

            });

            // if there are items in the 'selected' array, 
            // add only those that ar not
        } else if ($scope.selected.length > 0 && $scope.selected.length != $scope.data.length) {

            angular.forEach(collection, function (val) {

                var found = $scope.selected.indexOf(val.Id);

                if (found == -1) $scope.selected.push(val.Id);

            });

            // Otherwise, remove all items
        } else {

            $scope.selected = [];

        }

    };

    // Function to get data by selecting a single row
    $scope.select = function (id) {

        var found = $scope.selected.indexOf(id);

        if (found == -1) $scope.selected.push(id);

        else $scope.selected.splice(found, 1);

    }

    $scope.init = function () {
        $scope.GetLastBankStatementUploadDetails();
        $scope.GetLastMerchStatementUploadDetails();
        $scope.GetModeWiseTransactionDetails();
        $scope.GetModeWiseUnreconciledTransactions();
        $scope.GetTransactionsAging();
        $scope.GetDnrDnrCcUp();
        $scope.GetDeptWisePieChart();
        $scope.GetDeptWisePieChart1();
        $scope.GetBankWiseTransactionDetails();
        $scope.GetBankWiseMonthlyReconciledTransactionLineChart();
        $scope.GetUnReconciledTransactionToTotalTransactionRatioLineChart();
        $scope.GetNoOfTransactionsPendingToReconcile();
        $scope.GetBankStatementVsMerchStatementBarChart();
    }

    $scope.Clear = function () {
        $scope.Selected = false;

        $scope.Comment = "";
    }
   


    $scope.GetLastBankStatementUploadDetails = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "Dashboard/LastBankStatement",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $('#loading').hide();

            $scope.lastBankStatementList = response.data;

        });
        post.error(function (data, status) {
            $scope.submitted = false;

        });

    }

    $scope.GetLastMerchStatementUploadDetails = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "Dashboard/LastMerchStatement",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $('#loading2').hide();

            $scope.lastMechStatementList = response.data;

        });
        post.error(function (data, status) {
            $scope.submitted = false;

        });

    }

    $scope.GetModeWiseTransactionDetails = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "Dashboard/ModeWiseTransactionDetails",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.modeWiseTranDetailList = response.data;
            $('#loading3').hide();

        });
        post.error(function (data, status) {
            $scope.submitted = false;

        });

    }

    $scope.GetModeWiseUnreconciledTransactions = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "Dashboard/ModeWiseUnreconcuiledTransactionDetails",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.modeWiseUnreconciledTranDetailList = response.data;
            $('#loading4').hide();

        });
        post.error(function (data, status) {
            $scope.submitted = false;

        });

    }

    $scope.GetTransactionsAging = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "Dashboard/TransactionAgingDetails",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.tranAgingList = response.data;
        });
        post.error(function (data, status) {
            $scope.submitted = false;

        });

    }

    $scope.GetDnrDnrCcUp = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "Dashboard/DNRDNRCCUPDetails",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $('#loadingDnrUrCnp').hide();
            $scope.dnrDnrCcUpList = response.data;
        });
        post.error(function (data, status) {
            $scope.submitted = false;

        });

    }

    $scope.GetDeptWisePieChart = function () {
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "Dashboard/NoOfTransactions",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $('#loadingPieChart').hide();
            $scope.noOfTransaction = response.data;

            var total = $scope.noOfTransaction[0].TREASURYMANUALCOUNT + $scope.noOfTransaction[0].FINANCEMANUALCOUNT + $scope.noOfTransaction[0].AUTOCOUNT + $scope.noOfTransaction[0].NOTMATCHCOUNT;
           // Chart.defaults.global.total = total;
            // - PIE CHART -
            // -------------
            // Get context with jQuery - using jQuery's .get() method.
            var pieChartCanvas = $('#pieChart').get(0).getContext('2d');
            var pieChart = new Chart(pieChartCanvas);

            var PieData = [
                {
                    value: $scope.noOfTransaction[0].TREASURYMANUALCOUNT ,
                    color: '#f56954',
                    highlight: '#f56954',
                    label: 'TREASURY'
                },
                {
                    value: $scope.noOfTransaction[0].FINANCEMANUALCOUNT ,
                    color: '#00a65a',
                    highlight: '#00a65a',
                    label: 'FINANCE'
                },
                {
                    value: $scope.noOfTransaction[0].AUTOCOUNT ,
                    color: '#f39c12',
                    highlight: '#f39c12',
                    label: 'AUTO'
                },
                {
                    value: $scope.noOfTransaction[0].NOTMATCHCOUNT,
                    color: '#4286f4',
                    highlight: '#4286f4',
                    label: 'NOT MATCH'
                }
            ];



            var pieOptions = {
                // Boolean - Whether we should show a stroke on each segment
                segmentShowStroke: true,
                // String - The colour of each segment stroke
                segmentStrokeColor: '#fff',
                // Number - The width of each segment stroke
                segmentStrokeWidth: 1,
                // Number - The percentage of the chart that we cut out of the middle
                percentageInnerCutout: 0, // This is 0 for Pie charts
                // Number - Amount of animation steps
                animationSteps: 100,
                // String - Animation easing effect
                animationEasing: 'easeOutBounce',
                // Boolean - Whether we animate the rotation of the Doughnut
                animateRotate: true,
                // Boolean - Whether we animate scaling the Doughnut from the centre
                animateScale: false,
                // Boolean - whether to make the chart responsive to window resizing
                responsive: true,
                // Boolean - whether to maintain the starting aspect ratio or not when responsive, if set to false, will take up entire container
                maintainAspectRatio: false,
                // String - A legend template
                legendTemplate: '<ul class=\'<%=name.toLowerCase()%>-legend\'><% for (var i=0; i<segments.length; i++){%><li><span style=\'background-color:<%=segments[i].fillColor%>\'></span><%if(segments[i].label){%><%=segments[i].label%><%}%></li><%}%></ul>',
                // String - A tooltip template
                 tooltipTemplate: "<%= value %> <%= label %> (<%= (value / " + total + " * 100).toFixed(2) %>%) transactions"

            };


            // Create pie or douhnut chart
            // You can switch between pie and douhnut using the method below.
            pieChart.Doughnut(PieData, pieOptions);

        // -----------------
        // - END PIE CHART -
        // -----------------
        });
        post.error(function (data, status) {
            $scope.submitted = false;

        });
        //$scope.noOfTransaction.TREASURYMANUALCOUNT = 450;//DELETE
        //$scope.noOfTransaction.FINANCEMANUALCOUNT = 500;//DELETE
        //$scope.noOfTransaction.AUTOCOUNT = 50;//DELETE

        
    }

    $scope.GetDeptWisePieChart1 = function () {
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "Dashboard/NoOfTransactions1",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $('#loadingPieChart1').hide();
            $scope.noOfTransaction1 = response.data;

            var total1 = $scope.noOfTransaction1[0].TREASURYMANUALCOUNT + $scope.noOfTransaction1[0].FINANCEMANUALCOUNT + $scope.noOfTransaction1[0].AUTOCOUNT + $scope.noOfTransaction1[0].NOTMATCHCOUNT;
           // Chart.defaults.global.total = total1;
            // - PIE CHART -
            // -------------
            // Get context with jQuery - using jQuery's .get() method.
            var pieChartCanvas1 = $('#pieChart1').get(0).getContext('2d');
            var pieChart1 = new Chart(pieChartCanvas1);
            var PieData1 = [
                {
                    value: $scope.noOfTransaction1[0].TREASURYMANUALCOUNT,
                    color: '#f56954',
                    highlight: '#f56954',
                    label: 'TREASURY'
                },
                {
                    value: $scope.noOfTransaction1[0].FINANCEMANUALCOUNT,
                    color: '#00a65a',
                    highlight: '#00a65a',
                    label: 'FINANCE'
                },
                {
                    value: $scope.noOfTransaction1[0].AUTOCOUNT,
                    color: '#f39c12',
                    highlight: '#f39c12',
                    label: 'AUTO'
                },
                {
                    value: $scope.noOfTransaction1[0].NOTMATCHCOUNT,
                    color: '#4286f4',
                    highlight: '#4286f4',
                    label: 'NOT MATCH'
                }
            ];



            var pieOptions1 = {
                // Boolean - Whether we should show a stroke on each segment
                segmentShowStroke: true,
                // String - The colour of each segment stroke
                segmentStrokeColor: '#fff',
                // Number - The width of each segment stroke
                segmentStrokeWidth: 1,
                // Number - The percentage of the chart that we cut out of the middle
                percentageInnerCutout: 0, // This is 0 for Pie charts
                // Number - Amount of animation steps
                animationSteps: 100,
                // String - Animation easing effect
                animationEasing: 'easeOutBounce',
                // Boolean - Whether we animate the rotation of the Doughnut
                animateRotate: true,
                // Boolean - Whether we animate scaling the Doughnut from the centre
                animateScale: false,
                // Boolean - whether to make the chart responsive to window resizing
                responsive: true,
                // Boolean - whether to maintain the starting aspect ratio or not when responsive, if set to false, will take up entire container
                maintainAspectRatio: false,
                // String - A legend template
                legendTemplate: '<ul class=\'<%=name.toLowerCase()%>-legend\'><% for (var i=0; i<segments.length; i++){%><li><span style=\'background-color:<%=segments[i].fillColor%>\'></span><%if(segments[i].label){%><%=segments[i].label%><%}%></li><%}%></ul>',
                // String - A tooltip template
                tooltipTemplate: "<%= value %> <%= label %> (<%= (value / " + total1 + " * 100).toFixed(2) %>%) transactions"

            };


            // Create pie or douhnut chart
            // You can switch between pie and douhnut using the method below.
            pieChart1.Doughnut(PieData1, pieOptions1);

            // -----------------
            // - END PIE CHART -
            // -----------------
        });
        post.error(function (data, status) {
            $scope.submitted = false;

        });
        //$scope.noOfTransaction.TREASURYMANUALCOUNT = 450;//DELETE
        //$scope.noOfTransaction.FINANCEMANUALCOUNT = 500;//DELETE
        //$scope.noOfTransaction.AUTOCOUNT = 50;//DELETE


    }

    $scope.GetBankWiseTransactionDetails = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "Dashboard/NoOfTransactionsBankWise",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $('#loadingNoOfTrnBanWise').hide();
            $scope.bankWiseTransactions = response.data;
        });
        post.error(function (data, status) {
            $scope.submitted = false;

        });

    }

    $scope.GetNoOfTransactionsPendingToReconcile = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "Dashboard/NoOfTransactionsPendingToReconcile",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $('#loadingNoOfTrnPenToRec').hide();
            $scope.pendingToReconcileList = response.data;
        });
        post.error(function (data, status) {
            $scope.submitted = false;

        });

    }

    $scope.GetBankWiseMonthlyReconciledTransactionLineChart = function () {
        //var now = new Date();
        //var month = now.getMonth();
        //var months = ['January', 'February', 'March', 'April', 'May', 'June', 'July', 'August', 'September', 'October', 'November', 'December'];

        var monthNames = ["Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"];

        var today = new Date();
        var d;
        var month = [];

        for (var i = 11; i >= 0; i -= 1) {
            d = new Date(today.getFullYear(), today.getMonth() - i, 1);
            month.push(monthNames[d.getMonth()] + '-' + d.getFullYear());
        }

        var one = month[0];
        var two = month[1];
        var three = month[2];
        var four = month[3];
        var five = month[4];
        var six = month[5];
        var seven = month[6];
        var eight = month[7];
        var nine = month[8];
        var ten = month[9];
        var eleven = month[10];
        var twelve = month[11];

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "Dashboard/NoOfTransactionsBankWiseRatio",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $('#loadingLineChart1').hide();
            $scope.lineChart1 = response.data;

            //--------------
            //- Line Chart -
            //--------------

            var areaChartData = {
                labels: [one, two, three, four, five, six, seven, eight, nine, ten, eleven, twelve],
                datasets: [
                    {
                        label: 'Sampath',
                        fillColor: '#c60707',
                        strokeColor: '#c60707',
                        pointColor: '#c60707',
                        pointStrokeColor: '#c1c7d1',
                        pointHighlightFill: '#fff',
                        pointHighlightStroke: 'rgba(220,220,220,1)',
                        data: $scope.lineChart1[0]
                    },
                    {
                        label: 'BOC',
                        fillColor: '#c66607',
                        strokeColor: '#c66607',
                        pointColor: '#c66607',
                        pointStrokeColor: 'rgba(60,141,188,1)',
                        pointHighlightFill: '#fff',
                        pointHighlightStroke: 'rgba(60,141,188,1)',
                        data: $scope.lineChart1[1]
                    },
                    {
                        label: 'NTB',
                        fillColor: '#30c607',
                        strokeColor: '#30c607',
                        pointColor: '#30c607',
                        pointStrokeColor: 'rgba(60,141,188,1)',
                        pointHighlightFill: '#fff',
                        pointHighlightStroke: 'rgba(60,141,188,1)',
                        data: $scope.lineChart1[2]
                    },
                    {
                        label: 'Western Union',
                        fillColor: '#bc07c6',
                        strokeColor: '#bc07c6',
                        pointColor: '#bc07c6',
                        pointStrokeColor: 'rgba(60,141,188,1)',
                        pointHighlightFill: '#fff',
                        pointHighlightStroke: 'rgba(60,141,188,1)',
                        data: $scope.lineChart1[3]
                    },
                    {
                        label: 'HNB',
                        fillColor: '#070ac6',
                        strokeColor: '#070ac6',
                        pointColor: '#070ac6',
                        pointStrokeColor: 'rgba(60,141,188,1)',
                        pointHighlightFill: '#fff',
                        pointHighlightStroke: 'rgba(60,141,188,1)',
                        data: $scope.lineChart1[4]
                    },
                    {
                        label: 'Commercial Bank',
                        fillColor: '#f2ff00',
                        strokeColor: '#f2ff00',
                        pointColor: '#f2ff00',
                        pointStrokeColor: 'rgba(60,141,188,1)',
                        pointHighlightFill: '#fff',
                        pointHighlightStroke: 'rgba(60,141,188,1)',
                        data: $scope.lineChart1[5]
                    },
                    {
                        label: 'HSBC',
                        fillColor: '#ff3399',
                        strokeColor: '#ff3399',
                        pointColor: '#ff3399',
                        pointStrokeColor: 'rgba(60,141,188,1)',
                        pointHighlightFill: '#fff',
                        pointHighlightStroke: 'rgba(60,141,188,1)',
                        data: $scope.lineChart1[6]
                    },
                    {
                        label: 'Seylan Bank',
                        fillColor: '#000000',
                        strokeColor: '#000000',
                        pointColor: '#000000',
                        pointStrokeColor: 'rgba(60,141,188,1)',
                        pointHighlightFill: '#fff',
                        pointHighlightStroke: 'rgba(60,141,188,1)',
                        data: $scope.lineChart1[7]
                    }
                ]
            }

            var areaChartOptions = {
                //Boolean - If we should show the scale at all
                showScale: true,
                //Boolean - Whether grid lines are shown across the chart
                scaleShowGridLines: false,
                //String - Colour of the grid lines
                scaleGridLineColor: 'rgba(0,0,0,.05)',
                //Number - Width of the grid lines
                scaleGridLineWidth: 1,
                //Boolean - Whether to show horizontal lines (except X axis)
                scaleShowHorizontalLines: true,
                //Boolean - Whether to show vertical lines (except Y axis)
                scaleShowVerticalLines: true,
                //Boolean - Whether the line is curved between points
                bezierCurve: true,
                //Number - Tension of the bezier curve between points
                bezierCurveTension: 0.3,
                //Boolean - Whether to show a dot for each point
                pointDot: false,
                //Number - Radius of each point dot in pixels
                pointDotRadius: 4,
                //Number - Pixel width of point dot stroke
                pointDotStrokeWidth: 1,
                //Number - amount extra to add to the radius to cater for hit detection outside the drawn point
                pointHitDetectionRadius: 20,
                //Boolean - Whether to show a stroke for datasets
                datasetStroke: true,
                //Number - Pixel width of dataset stroke
                datasetStrokeWidth: 2,
                //Boolean - Whether to fill the dataset with a color
                datasetFill: true,
                //String - A legend template
                legendTemplate: '<ul class="<%=name.toLowerCase()%>-legend"><% for (var i=0; i<datasets.length; i++){%><li><span style="background-color:<%=datasets[i].lineColor%>"></span><%if(datasets[i].label){%><%=datasets[i].label%><%}%></li><%}%></ul>',
                //Boolean - whether to maintain the starting aspect ratio or not when responsive, if set to false, will take up entire container
                maintainAspectRatio: true,
                //Boolean - whether to make the chart responsive to window resizing
                responsive: true
            }



            //-------------
            //- LINE CHART -
            //--------------
            var lineChartCanvas = $('#lineChart').get(0).getContext('2d')
            var lineChart = new Chart(lineChartCanvas)
            var lineChartOptions = areaChartOptions
            lineChartOptions.datasetFill = false
            lineChart.Line(areaChartData, lineChartOptions)


            
        });
        post.error(function (data, status) {
            $scope.submitted = false;

        });




    }

    $scope.GetUnReconciledTransactionToTotalTransactionRatioLineChart = function () {
        var monthNames = ["Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"];

        var today = new Date();
        var d;
        var month = [];

        for (var i = 11; i >= 0; i -= 1) {
            d = new Date(today.getFullYear(), today.getMonth() - i, 1);
            month.push(monthNames[d.getMonth()] + '-' + d.getFullYear());
        }

        var one = month[0];
        var two = month[1];
        var three = month[2];
        var four = month[3];
        var five = month[4];
        var six = month[5];
        var seven = month[6];
        var eight = month[7];
        var nine = month[8];
        var ten = month[9];
        var eleven = month[10];
        var twelve = month[11];

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "Dashboard/NoOfTransactionToTotalTransactionRatio",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $('#loadingLineChart2').hide();
            $scope.transactionToTotalTran = response.data;

            //--------------
            //- AREA CHART -
            //--------------

            var areaChartData = {
                labels: [one, two, three, four, five, six, seven, eight, nine, ten, eleven, twelve],
                datasets: [
                    {
                        label: 'Electronics',
                        fillColor: '#4d6600',
                        strokeColor: '#4d6600',
                        pointColor: '#4d6600',
                        pointStrokeColor: '#c1c7d1',
                        pointHighlightFill: '#fff',
                        pointHighlightStroke: 'rgba(220,220,220,1)',
                        data: $scope.transactionToTotalTran
                    }
                ]
            }

            var areaChartOptions = {
                legend: {
                    position: 'top',
                },
                //Boolean - If we should show the scale at all
                showScale: true,
                //Boolean - Whether grid lines are shown across the chart
                scaleShowGridLines: false,
                //String - Colour of the grid lines
                scaleGridLineColor: 'rgba(0,0,0,.05)',
                //Number - Width of the grid lines
                scaleGridLineWidth: 1,
                //Boolean - Whether to show horizontal lines (except X axis)
                scaleShowHorizontalLines: true,
                //Boolean - Whether to show vertical lines (except Y axis)
                scaleShowVerticalLines: true,
                //Boolean - Whether the line is curved between points
                bezierCurve: true,
                //Number - Tension of the bezier curve between points
                bezierCurveTension: 0.3,
                //Boolean - Whether to show a dot for each point
                pointDot: false,
                //Number - Radius of each point dot in pixels
                pointDotRadius: 4,
                //Number - Pixel width of point dot stroke
                pointDotStrokeWidth: 1,
                //Number - amount extra to add to the radius to cater for hit detection outside the drawn point
                pointHitDetectionRadius: 20,
                //Boolean - Whether to show a stroke for datasets
                datasetStroke: true,
                //Number - Pixel width of dataset stroke
                datasetStrokeWidth: 2,
                //Boolean - Whether to fill the dataset with a color
                datasetFill: true,
                //String - A legend template
                legendTemplate: '<ul class="<%=name.toLowerCase()%>-legend"><% for (var i=0; i<datasets.length; i++){%><li><span style="background-color:<%=datasets[i].lineColor%>"></span><%if(datasets[i].label){%><%=datasets[i].label%><%}%></li><%}%></ul>',
                //Boolean - whether to maintain the starting aspect ratio or not when responsive, if set to false, will take up entire container
                maintainAspectRatio: true,
                //Boolean - whether to make the chart responsive to window resizing
                responsive: true,

            }

            //-------------
            //- LINE CHART -
            //--------------
            var lineChartCanvas = $('#lineChart2').get(0).getContext('2d')
            var lineChart = new Chart(lineChartCanvas)
            var lineChartOptions = areaChartOptions
            lineChartOptions.datasetFill = false
            lineChart.Line(areaChartData, lineChartOptions)


        });
        post.error(function (data, status) {
            $scope.submitted = false;

        });


       


    }

    $scope.GetBankStatementVsMerchStatementBarChart = function () {
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "Dashboard/BankStatementVsMerchStatementBarChart",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $('#loadingAgingBarChart').hide();
            $scope.BsVsMs = response.data;


            var areaChartData = {
                labels: ['0-3 month', '3-6 month', '6-12 month', 'over 1 year'],
                datasets: [
                    {
                        label: 'Bank Statement',
                        fillColor: 'rgba(210, 214, 222, 1)',
                        strokeColor: 'rgba(210, 214, 222, 1)',
                        pointColor: 'rgba(210, 214, 222, 1)',
                        pointStrokeColor: '#c1c7d1',
                        pointHighlightFill: '#fff',
                        pointHighlightStroke: 'rgba(220,220,220,1)',
                        data: [$scope.BsVsMs[0].BS_COUNT0TO3 / 1000000, $scope.BsVsMs[0].BS_COUNT3TO6 / 1000000, $scope.BsVsMs[0].BS_COUNT6TO12 / 1000000, $scope.BsVsMs[0].BS_COUNT_OVER1YR / 1000000]
                    },
                    {
                        label: 'Merchant Statement',
                        fillColor: 'rgba(60,141,188,0.9)',
                        strokeColor: 'rgba(60,141,188,0.8)',
                        pointColor: '#3b8bba',
                        pointStrokeColor: 'rgba(60,141,188,1)',
                        pointHighlightFill: '#fff',
                        pointHighlightStroke: 'rgba(60,141,188,1)',
                        data: [$scope.BsVsMs[0].MS_COUNT0TO3 / 1000000, $scope.BsVsMs[0].MS_COUNT3TO6 / 1000000, $scope.BsVsMs[0].MS_COUNT6TO12 / 1000000, $scope.BsVsMs[0].MS_COUNT_OVER1YR / 1000000]

                    }
                ]
            }

            //-------------
            //- BAR CHART -
            //-------------
            var barChartCanvas = $('#barChart').get(0).getContext('2d')
            var barChart = new Chart(barChartCanvas)
            var barChartData = areaChartData
            barChartData.datasets[1].fillColor = '#00a65a'
            barChartData.datasets[1].strokeColor = '#00a65a'
            barChartData.datasets[1].pointColor = '#00a65a'

            var barChartOptions = {
                          
                //scaleLabel: function (valuePayload) {
                //    return Number(valuePayload.value) + 'M';
                 
                //},
                scaleLabel: "<%= Number(value) + ' M'%>",
                multiTooltipTemplate: function (label) {
                    return  label.value.toFixed(2).toString() + 'M';
                } ,
                //Boolean - Whether the scale should start at zero, or an order of magnitude down from the lowest value
                scaleBeginAtZero: true,
                //Boolean - Whether grid lines are shown across the chart
                scaleShowGridLines: true,
                //String - Colour of the grid lines
                scaleGridLineColor: 'rgba(0,0,0,.05)',
                //Number - Width of the grid lines
                scaleGridLineWidth: 1,
                //Boolean - Whether to show horizontal lines (except X axis)
                scaleShowHorizontalLines: true,
                //Boolean - Whether to show vertical lines (except Y axis)
                scaleShowVerticalLines: true,
                //Boolean - If there is a stroke on each bar
                barShowStroke: true,
                //Number - Pixel width of the bar stroke
                barStrokeWidth: 2,
                //Number - Spacing between each of the X value sets
                barValueSpacing: 5,
                //Number - Spacing between data sets within X values
                barDatasetSpacing: 1,
                //String - A legend template
                legendTemplate: '<ul class="<%=name.toLowerCase()%>-legend"><% for (var i=0; i<datasets.length; i++){%><li><span style="background-color:<%=datasets[i].fillColor%>"></span><%if(datasets[i].label){%><%=datasets[i].label%><%}%></li><%}%></ul>',
                //Boolean - whether to make the chart responsive

                responsive: true,
                maintainAspectRatio: true
            }

            barChartOptions.datasetFill = false
            barChart.Bar(barChartData, barChartOptions)
        });
        post.error(function (data, status) {
            $scope.submitted = false;

        });

       


    }

    $scope.GetTreasuryLastFreezeList = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "Dashboard/AllTreasuryLastFreezeList",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.lastFreezeList = response.data;
        });
        post.error(function (data, status) {
            $scope.submitted = false;

        });

    }

    $scope.GetFinanceLastFreezeList = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "Dashboard/AllFinanceLastFreezeList",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.lastFreezeList2 = response.data;
        });
        post.error(function (data, status) {
            $scope.submitted = false;

        });

    }

    $scope.GetUnderremitanceList = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "Dashboard/AllUnderremitanceList",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.underremitanceList = response.data;
        });
        post.error(function (data, status) {
            $scope.submitted = false;

        });

    }

    $scope.GetCCOfflineList = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "Dashboard/CcOfflineList",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.ccOfflineList = response.data;
        });
        post.error(function (data, status) {
            $scope.submitted = false;

        });

    }

    $scope.GetTransactionBookingList = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "Dashboard/TransactionBookingList",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.transactionBookingList = response.data;
        });
        post.error(function (data, status) {
            $scope.submitted = false;

        });

    }

    $scope.GetTransactionReserveList = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "Dashboard/TransactionReserveList",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.transactionReserveList = response.data;
        });
        post.error(function (data, status) {
            $scope.submitted = false;

        });

    }
});