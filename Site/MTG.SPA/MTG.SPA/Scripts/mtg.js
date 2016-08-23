var mtgApp = angular.module('mtgApp', ['ngRoute']);
mtgApp.controller('LandingPageController', LandingPageController);

// config setup
var configFunction = function ($routeProvider) {
    $routeProvider.
        when('/', {
            templateUrl: 'p/home',
            title: 'Meet The Giant'
        })
        .when('/music', {
            templateUrl: 'p/music',
            title: 'Music'
        })
        .when('/media', {
            templateUrl: 'p/media',
            title: 'Media'
        })
        .when('/shows', {
            templateUrl: 'p/shows',
            title: 'Shows'
        })
        .when('/reel', {
          templateUrl: 'p/reel',
          title: 'Reel'
        })
        .when('/bio', {
            templateUrl: 'p/bio',
            title: 'Bio'
        });
}
configFunction.$inject = ['$routeProvider'];
mtgApp.config(configFunction);

// run setup
var runFunction = function($rootScope) {
    $rootScope.$on("$routeChangeSuccess", function (event, currentRoute, previousRoute) {
        $rootScope.title = currentRoute.title;
    });
}
runFunction.$inject = ['$rootScope'];
mtgApp.run(runFunction);