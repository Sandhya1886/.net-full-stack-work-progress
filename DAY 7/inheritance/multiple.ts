
interface Camera {
    takePhoto(): void;
}

interface MusicPlayer {
    playMusic(): void;
}

class Smartphone implements Camera, MusicPlayer {

    takePhoto(): void {
        console.log("Smartphone is taking a photo");
    }

    playMusic(): void {
        console.log("Smartphone is playing music");
    }

    makeCall(): void {
        console.log("Smartphone is making a call");
    }
}

const phone = new Smartphone();

phone.takePhoto();
phone.playMusic();
phone.makeCall();