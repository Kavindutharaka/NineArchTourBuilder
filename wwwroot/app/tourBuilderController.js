(function () {
    'use strict';

    angular
        .module('tourBuilderApp')
        .controller('TourBuilderController', TourBuilderController);

    TourBuilderController.$inject = ['$http', '$window', '$timeout'];

    function TourBuilderController($http, $window, $timeout) {
        var vm = this;

        // Master data
        vm.hotels = [];
        vm.itineraryTemplates = [];
        vm.vehicles = [];
        vm.defaultInclusions = [];
        vm.defaultExclusions = [];

        // Form data
        vm.clientName = '';
        vm.arrivalDate = '';
        vm.departureDate = '';
        vm.tourTitle = 'Hill Country & City Charms';
        vm.hotelCategory = '5 Star';
        vm.mealPlan = 'BB';
        vm.numberOfNights = 4;
        vm.selectedVehicleId = 1;
        vm.totalCost = 0;
        vm.currencyCode = 'USD';
        vm.days = [];
        vm.inclusions = [];
        vm.exclusions = [];
        vm.newInclusion = '';
        vm.newExclusion = '';

        // UI state
        vm.isLoading = false;
        vm.isGenerating = false;
        vm.loadError = null;
        vm.generateError = null;

        // Methods
        vm.addDay = addDay;
        vm.removeDay = removeDay;
        vm.onItinerarySelected = onItinerarySelected;
        vm.onHotelSelected = onHotelSelected;
        vm.generatePdf = generatePdf;
        vm.addInclusion = addInclusion;
        vm.removeInclusion = removeInclusion;
        vm.addExclusion = addExclusion;
        vm.removeExclusion = removeExclusion;
        vm.getSelectedVehicle = getSelectedVehicle;
        vm.moveDay = moveDay;

        activate();

        function activate() {
            vm.isLoading = true;
            $http.get('/api/masterdata')
                .then(function (response) {
                    var data = response.data;
                    vm.hotels = data.hotels;
                    vm.itineraryTemplates = data.itineraryTemplates;
                    vm.vehicles = data.vehicles;
                    vm.defaultInclusions = data.defaultInclusions;
                    vm.defaultExclusions = data.defaultExclusions;

                    // Pre-populate inclusions/exclusions
                    vm.inclusions = angular.copy(vm.defaultInclusions);
                    vm.exclusions = angular.copy(vm.defaultExclusions);

                    // Add first day by default
                    addDay();
                })
                .catch(function (error) {
                    vm.loadError = 'Failed to load master data. Please refresh the page.';
                    console.error('Error loading master data:', error);
                })
                .finally(function () {
                    vm.isLoading = false;
                });
        }

        function addDay() {
            vm.days.push({
                dayNumber: vm.days.length + 1,
                itineraryTemplateId: null,
                itineraryDescription: '',
                highlights: '',
                itineraryImageUrl: '',
                hotelId: null,
                hotelName: '',
                hotelDescription: '',
                hotelImageUrl: '',
                hotelStarRating: '',
                hotelLocation: '',
                meals: 'Breakfast included'
            });
        }

        function removeDay(index) {
            vm.days.splice(index, 1);
            // Re-number days
            for (var i = 0; i < vm.days.length; i++) {
                vm.days[i].dayNumber = i + 1;
            }
        }

        function moveDay(index, direction) {
            var newIndex = index + direction;
            if (newIndex < 0 || newIndex >= vm.days.length) return;
            var temp = vm.days[index];
            vm.days[index] = vm.days[newIndex];
            vm.days[newIndex] = temp;
            // Re-number
            for (var i = 0; i < vm.days.length; i++) {
                vm.days[i].dayNumber = i + 1;
            }
        }

        function onItinerarySelected(day) {
            if (!day.itineraryTemplateId) return;
            var template = vm.itineraryTemplates.find(function (t) {
                return t.id === day.itineraryTemplateId;
            });
            if (template) {
                day.itineraryDescription = template.description;
                day.highlights = template.highlights;
                day.itineraryImageUrl = template.imageUrl;
            }
        }

        function onHotelSelected(day) {
            if (!day.hotelId) return;
            var hotel = vm.hotels.find(function (h) {
                return h.id === day.hotelId;
            });
            if (hotel) {
                day.hotelName = hotel.name;
                day.hotelDescription = hotel.description;
                day.hotelImageUrl = hotel.imageUrl;
                day.hotelStarRating = hotel.starRating;
                day.hotelLocation = hotel.location;
            }
        }

        function getSelectedVehicle() {
            if (!vm.selectedVehicleId || !vm.vehicles.length) return null;
            return vm.vehicles.find(function (v) {
                return v.id === vm.selectedVehicleId;
            });
        }

        function addInclusion() {
            if (vm.newInclusion && vm.newInclusion.trim()) {
                vm.inclusions.push(vm.newInclusion.trim());
                vm.newInclusion = '';
            }
        }

        function removeInclusion(index) {
            vm.inclusions.splice(index, 1);
        }

        function addExclusion() {
            if (vm.newExclusion && vm.newExclusion.trim()) {
                vm.exclusions.push(vm.newExclusion.trim());
                vm.newExclusion = '';
            }
        }

        function removeExclusion(index) {
            vm.exclusions.splice(index, 1);
        }

        function generatePdf() {
            if (!vm.clientName) {
                vm.generateError = 'Please enter a client name.';
                return;
            }
            if (vm.days.length === 0) {
                vm.generateError = 'Please add at least one day to the itinerary.';
                return;
            }

            vm.generateError = null;
            vm.isGenerating = true;

            var payload = {
                clientName: vm.clientName,
                arrivalDate: vm.arrivalDate,
                departureDate: vm.departureDate,
                tourTitle: vm.tourTitle,
                hotelCategory: vm.hotelCategory,
                mealPlan: vm.mealPlan,
                numberOfNights: vm.numberOfNights,
                days: vm.days,
                selectedVehicleId: vm.selectedVehicleId,
                totalCost: vm.totalCost || 0,
                currencyCode: vm.currencyCode,
                inclusions: vm.inclusions,
                exclusions: vm.exclusions
            };

            $http({
                method: 'POST',
                url: '/api/pdf/generate',
                data: payload,
                responseType: 'arraybuffer'
            }).then(function (response) {
                var blob = new Blob([response.data], { type: 'application/pdf' });
                var url = $window.URL.createObjectURL(blob);

                // Extract filename from Content-Disposition header
                var contentDisposition = response.headers('Content-Disposition');
                var fileName = '9Arch_TourPackage.pdf';
                if (contentDisposition) {
                    var match = contentDisposition.match(/filename[^;=\n]*=((['"]).*?\2|[^;\n]*)/);
                    if (match && match[1]) {
                        fileName = match[1].replace(/['"]/g, '');
                    }
                }

                var a = document.createElement('a');
                a.href = url;
                a.download = fileName;
                document.body.appendChild(a);
                a.click();
                $timeout(function () {
                    document.body.removeChild(a);
                    $window.URL.revokeObjectURL(url);
                }, 100);
            }).catch(function (error) {
                vm.generateError = 'Failed to generate PDF. Please try again.';
                console.error('PDF generation error:', error);
            }).finally(function () {
                vm.isGenerating = false;
            });
        }
    }
})();
