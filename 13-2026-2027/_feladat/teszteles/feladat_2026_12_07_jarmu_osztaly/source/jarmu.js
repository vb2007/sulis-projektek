class Jarmu { 
    // Ez működésben egy absztrakt osztály, mivel a megvalósítatlan metódusok felül vannak írva a leszármazottakban, viszont vannak közös, megvalósított metódus is.

    constructor(sebesseg, uzemanyag) {
        this.sebesseg = sebesseg;
        this.uzemanyag = uzemanyag
    }

    gyorsitas() {}
    
    lassitas() {}

    tankolas() {
        this.uzemanyag = 100;
        allapotFrissites();
    }
}

class Motor extends Jarmu {

    constructor(sebesseg, uzemanyag) {
        super(sebesseg, uzemanyag);
    }

    gyorsitas() {
        let ertek = parseInt(prompt("Kérlek add meg, hogy mennyivel szeretnél gyorsulni!"), 10);
    
        if (ertek > 0 && ertek < 300) {
            if (this.uzemanyag <= 2) {
                motorHibaUzenet.innerHTML = "Tankolnod kell mielőtt bármi mást csinálhatsz!";
                setTimeout(function(){
                    motorHibaUzenet.innerHTML = "";
                }, 3000);
            }
            else {
                if (this.sebesseg + ertek <= 300) {
                    this.sebesseg += ertek;
                    this.uzemanyag -= Math.round(ertek / 7);
                    allapotFrissites();
                }
                else {
                    motorHibaUzenet.innerHTML = "A végsebesség 300 km/h, nem lehet ennyit gyorsítani!";
                    setTimeout(function(){
                        motorHibaUzenet.innerHTML = "";
                    }, 3000);
                }
            }
        } else {
            alert("Hibás vagy üres paramétert adtál meg!");  
        }
    }

    lassitas() {
        let ertek = parseInt(prompt("Kérlek add meg, hogy mennyivel szeretnél lassulni!"), 10);
    
        if (ertek > 0 && ertek < 300) {
            if (this.uzemanyag <= 2) {
                motorHibaUzenet.innerHTML = "Tankolnod kell mielőtt bármi mást csinálhatsz!";
                setTimeout(function(){
                    motorHibaUzenet.innerHTML = "";
                }, 3000);
            }
            else {
                if (this.sebesseg - ertek >= 0) {
                    this.sebesseg -= ertek;
                    this.uzemanyag -= Math.round(ertek / 15);
                    allapotFrissites();
                }
                else {
                    motorHibaUzenet.innerHTML = "A minimum sebesség 0 km/h, nem lehet ennyit lassítani!";
                    setTimeout(function(){
                        motorHibaUzenet.innerHTML = "";
                    }, 3000);
                }
            }
        } else {
            alert("Hibás vagy üres paramétert adtál meg!");  
        }
    }

    egykerekezes() {
        if (this.sebesseg >= 60) {
            motorSikerUzenet.innerHTML = "Sikeres egykerekezés!";
            setTimeout(function(){
                motorSikerUzenet.innerHTML = "";
            }, 3000);
        }
        else {
            motorHibaUzenet.innerHTML = "Sikertelen egykerekezés! Túl alacsony a sebesség!";
            setTimeout(function(){
                motorHibaUzenet.innerHTML = "";
            }, 3000);
        }
    }
}

class Kamion extends Jarmu {

    constructor(sebesseg, uzemanyag, maxTeherbiras, rakomany) {
        super(sebesseg, uzemanyag);
        this.maxTeherbiras = maxTeherbiras;
        this.rakomany = rakomany;
    }

    gyorsitas() {
        let ertek = parseInt(prompt("Kérlek add meg, hogy mennyivel szeretnél gyorsulni!"), 10);
    
        if (ertek > 0 && ertek < 140) {
            if (this.uzemanyag <= 2) {
                kamionHibaUzenet.innerHTML = "Tankolnod kell mielőtt bármi mást csinálhatsz!";
                setTimeout(function(){
                    kamionHibaUzenet.innerHTML = "";
                }, 3000);
            }
            else {
                if (this.sebesseg + ertek <= 140) {
                    this.sebesseg += ertek;
                    this.uzemanyag -= Math.round(ertek / 7);
                    allapotFrissites();
                }
                else {
                    kamionHibaUzenet.innerHTML = "A végsebesség 140 km/h, nem lehet ennyit gyorsítani!";
                    setTimeout(function(){
                        kamionHibaUzenet.innerHTML = "";
                    }, 3000);
                }
            }
        } else {
            alert("Hibás vagy üres paramétert adtál meg!");  
        }
    }

    lassitas() {
        let ertek = parseInt(prompt("Kérlek add meg, hogy mennyivel szeretnél lassulni!"), 10);
    
        if (ertek > 0 && ertek < 140) {
            if (this.uzemanyag <= 2) {
                kamionHibaUzenet.innerHTML = "Tankolnod kell mielőtt bármi mást csinálhatsz!";
                setTimeout(function(){
                    kamionHibaUzenet.innerHTML = "";
                }, 3000);
            }
            else {
                if (this.sebesseg - ertek >= 0) {
                    this.sebesseg -= ertek;
                    this.uzemanyag -= Math.round(ertek / 15);
                    allapotFrissites();
                }
                else {
                    kamionHibaUzenet.innerHTML = "A minimum sebesség 0 km/h, nem lehet ennyit lassítani!";
                    setTimeout(function(){
                        kamionHibaUzenet.innerHTML = "";
                    }, 3000);
                }
            }
        } else {
            alert("Hibás vagy üres paramétert adtál meg!");  
        }
    }

    felrakodas() {

        let ertek = parseInt(prompt("Kérlek add meg, hogy mennyit szeretnél felrakodni!"), 10);

        if (ertek > 0 && ertek < 12) {
            if (this.sebesseg > 0) {
                kamionHibaUzenet.innerHTML = "Meg kell állnod (azaz sebességednek 0 km/h-nak lennie), ahhoz hogy felrakodj!";
                setTimeout(function(){
                    kamionHibaUzenet.innerHTML = "";
                }, 3000);
            }
            else {
                if (this.rakomany + ertek <= this.maxTeherbiras) {
                    this.rakomany += ertek;
                    allapotFrissites();
                    kamionSikerUzenet.innerHTML = "Sikeres felrakodás!";
                    setTimeout(function(){
                        kamionSikerUzenet.innerHTML = "";
                    }, 3000);
                }
                else {
                    kamionHibaUzenet.innerHTML = `A kamion maximum teherbírása ${this.maxTeherbiras} tonna, nem lehet ennyit felrakodni!`;
                    setTimeout(function(){
                        kamionHibaUzenet.innerHTML = "";
                    }, 3000);
                }
            }
        } else {
            alert("Hibás vagy üres paramétert adtál meg!");  
        }
    }

    lerakodas() {

        let ertek = parseInt(prompt("Kérlek add meg, hogy mennyit szeretnél felrakodni!"), 10);

        if (ertek > 0 && ertek < 12) {
            if (this.sebesseg > 0) {
                kamionHibaUzenet.innerHTML = "Meg kell állnod (sebességednek 0 km/h-nak lennie), ahhoz hogy felrakodj!";
                setTimeout(function(){
                    kamionHibaUzenet.innerHTML = "";
                }, 3000);
            }
            else {
                if (this.rakomany - ertek >= 0) {
                    this.rakomany -= ertek;
                    allapotFrissites();
                    kamionSikerUzenet.innerHTML = "Sikeres lerakodás!";
                    setTimeout(function(){
                        kamionSikerUzenet.innerHTML = "";
                    }, 3000);
                }
                else {
                    kamionHibaUzenet.innerHTML = "A rakomány nem lehet negatív mennyiségű, nem lehet ennyit lerakodni!";
                    setTimeout(function(){
                        kamionHibaUzenet.innerHTML = "";
                    }, 3000);
                }
            }
        } else {
            alert("Hibás vagy üres paramétert adtál meg!");  
        }
    }
}

let motor = new Motor(120, 70);
let kamion = new Kamion(75, 40, 12, 3);

const motorJelenlegiUzemanyag = document.getElementById("motorJelenlegiUzemanyag");
const motorJelenlegiSebesseg = document.getElementById("motorJelenlegiSebesseg");
const motorHibaUzenet = document.getElementById("motorHibaUzenet");
const motorSikerUzenet = document.getElementById("motorSikerUzenet");

const kamionJelenlegiUzemanyag = document.getElementById("kamionJelenlegiUzemanyag");
const kamionJelenlegiSebesseg = document.getElementById("kamionJelenlegiSebesseg");
const kamionJelenlegiRakomany = document.getElementById("kamionJelenlegiRakomany");
const kamionHibaUzenet = document.getElementById("kamionHibaUzenet");
const kamionSikerUzenet = document.getElementById("kamionSikerUzenet");

const allapotFrissites = () => {
    motorJelenlegiUzemanyag.innerHTML = `Jelenlegi üzemanyag szint: ${motor.uzemanyag}%`;
    motorJelenlegiSebesseg.innerHTML = `Jelenlegi sebesség: ${motor.sebesseg} km/h`;
    kamionJelenlegiUzemanyag.innerHTML = `Jelenlegi üzemanyag szint: ${kamion.uzemanyag}%`;
    kamionJelenlegiSebesseg.innerHTML = `Jelenlegi sebesség: ${kamion.sebesseg} km/h`;
    kamionJelenlegiRakomany.innerHTML = `Jelenlegi sebesség: ${kamion.rakomany} tonna`;
}