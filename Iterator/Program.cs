using Iterator;

var pancake = new PancakeHouseMenu();
var diner = new DinerMenu();

var waitress = new Waitress(pancake, diner);
waitress.PrintMenu();