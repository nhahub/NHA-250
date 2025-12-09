// Favorites Toggle - AJAX Implementation
// PHASE 3: Feature #2

document.addEventListener('DOMContentLoaded', function() {
    // Handle favorite toggle clicks
    const favoriteButtons = document.querySelectorAll('.favorite-btn, .btn-favorite');
    
    favoriteButtons.forEach(button => {
        button.addEventListener('click', function(e) {
            e.preventDefault();
            e.stopPropagation();
            
            const workspaceId = this.dataset.workspaceId;
            toggleFavorite(workspaceId, this);
        });
    });
});

async function toggleFavorite(workspaceId, button) {
    try {
        const response = await fetch('/Favorites/Toggle', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/x-www-form-urlencoded',
            },
            body: `workspaceId=${workspaceId}`
        });
        
        const result = await response.json();
        
        if (result.success) {
            // Update icon
            const icon = button.querySelector('i');
            if (result.isFavorite) {
                icon.classList.remove('bi-heart');
                icon.classList.add('bi-heart-fill');
                button.classList.add('active');
            } else {
                icon.classList.remove('bi-heart-fill');
                icon.classList.add('bi-heart');
                button.classList.remove('active');
            }
        } else {
            alert(result.message || 'Error updating favorite');
        }
    } catch (error) {
        console.error('Error toggling favorite:', error);
        alert('Error updating favorite. Please try again.');
    }
}

