

// carousel play/stop button
        var myCarouselElement = document.getElementById('carouselId');
        var carousel = new bootstrap.Carousel(myCarouselElement, {
            interval: 5000, // Autoplay interval in ms
            ride: 'carousel',
        });

        var playPauseButton = document.getElementById('carouselPlayPause');
        var playPauseIcon = playPauseButton.querySelector('i');
        var playPauseText = document.getElementById('playPauseText');
        var prevButton = document.getElementById('icon-prev');
        var nextButton = document.getElementById('icon-next');
        var indicators = carouselId.querySelectorAll('.carousel-indicators button:not(#carouselPlayPause)');

        // Add click event listeners
        playPauseButton.addEventListener('click', function () {
            // Check if the current icon is 'fa-pause' (meaning it's currently playing)
            if (playPauseIcon.classList.contains('fa-pause')) {
                // Pause the carousel
                carousel.pause();
                // Change icon to 'fa-play' and text to 'Play'
                playPauseIcon.classList.remove('fa-pause');
                playPauseIcon.classList.add('fa-play');
                playPauseText.textContent = 'Play';
                playPauseButton.setAttribute('aria-label', 'Play');
            } 
            else {
                // Cycle the carousel (play)
                carousel.cycle();
                // Change icon to 'fa-pause' and text to 'Pause'
                playPauseIcon.classList.remove('fa-play');
                playPauseIcon.classList.add('fa-pause');
                playPauseText.textContent = 'Pause';
                playPauseButton.setAttribute('aria-label', 'Pause');
            }
        });

        prevButton.addEventListener('click', function () {
                carousel.prev();
                // Pause the carousel
                carousel.pause();
                // Change icon to 'fa-play' and text to 'Play'
                playPauseIcon.classList.remove('fa-pause');
                playPauseIcon.classList.add('fa-play');
                playPauseText.textContent = 'Play';
                playPauseButton.setAttribute('aria-label', 'Play');
        });

        nextButton.addEventListener('click', function () {
            // Pause the carousel
                carousel.next();
                // Pause the carousel
                carousel.pause();
                // Change icon to 'fa-play' and text to 'Play'
                playPauseIcon.classList.remove('fa-pause');
                playPauseIcon.classList.add('fa-play');
                playPauseText.textContent = 'Play';
                playPauseButton.setAttribute('aria-label', 'Play');
        });

        // Add click event listeners to each indicator
        indicators.forEach(function(indicator) {
        indicator.addEventListener('click', function() {

            indicators.forEach(ind => {
            ind.classList.remove('active');
            });
            indicator.classList.add('active');

            var num = indicator.getAttribute('data-bs-slide-to');

            carousel.to(num);
            carousel.pause();
            
         // Change icon to 'fa-play' and text to 'Play'
            playPauseIcon.classList.remove('fa-pause');
            playPauseIcon.classList.add('fa-play');
            playPauseText.textContent = 'Play';
            playPauseButton.setAttribute('aria-label', 'Play');
        });
        });
        