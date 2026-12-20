/**
 * NexusMarket E-Commerce — Client-side Interaction & UX Enhancements
 */

/* ============================================================
   NEXUSMARKET TOAST NOTIFICATION ENGINE
   ============================================================ */
(function () {
    'use strict';

    var TOAST_CONFIG = {
        success: {
            title:    'Success',
            icon:     '<i class="bi bi-check-circle-fill" aria-hidden="true"></i>',
            duration: 4000
        },
        error: {
            title:    'Error',
            icon:     '<i class="bi bi-x-circle-fill" aria-hidden="true"></i>',
            duration: 6000
        },
        warning: {
            title:    'Warning',
            icon:     '<i class="bi bi-exclamation-triangle-fill" aria-hidden="true"></i>',
            duration: 5000
        },
        info: {
            title:    'Notice',
            icon:     '<i class="bi bi-info-circle-fill" aria-hidden="true"></i>',
            duration: 4000
        }
    };

    /* Lazy-create the global toast container */
    function getContainer() {
        var el = document.getElementById('nx-toast-container');
        if (!el) {
            el = document.createElement('div');
            el.id = 'nx-toast-container';
            el.setAttribute('aria-live', 'polite');
            el.setAttribute('aria-atomic', 'false');
            el.setAttribute('role', 'status');
            document.body.appendChild(el);
        }
        return el;
    }

    /**
     * Show a single toast.
     * @param {string} type       — 'success' | 'error' | 'warning' | 'info'
     * @param {string} message    — Human-readable message string
     * @param {string} [actionUrl]  — Optional action URL (e.g. '/Cart')
     * @param {string} [actionText] — Optional action button text (e.g. 'View Cart')
     */
    window.NxToast = function (type, message, actionUrl, actionText) {
        if (!message) return;

        var cfg = TOAST_CONFIG[type] || TOAST_CONFIG.info;
        var duration = cfg.duration;

        /* Build DOM */
        var toast = document.createElement('div');
        toast.className = 'nx-toast nx-toast--' + type;
        toast.setAttribute('role', 'alert');
        toast.setAttribute('aria-live', type === 'error' ? 'assertive' : 'polite');
        toast.setAttribute('aria-atomic', 'true');

        var actionHtml = '';
        if (actionUrl && actionText) {
            actionHtml =
                '<div class="nx-toast__action mt-2">' +
                    '<a href="' + escapeHtml(actionUrl) + '" class="nx-toast__action-btn">' +
                        '<i class="bi bi-cart3 me-1"></i>' + escapeHtml(actionText) + ' <i class="bi bi-arrow-right ms-1"></i>' +
                    '</a>' +
                '</div>';
        }

        toast.innerHTML =
            '<div class="nx-toast__body">' +
                '<div class="nx-toast__icon" aria-hidden="true">' + cfg.icon + '</div>' +
                '<div class="nx-toast__text">' +
                    '<div class="nx-toast__title">' + escapeHtml(cfg.title) + '</div>' +
                    '<div class="nx-toast__message">' + escapeHtml(message) + '</div>' +
                    actionHtml +
                '</div>' +
                '<button type="button" class="nx-toast__close" aria-label="Dismiss notification">' +
                    '<i class="bi bi-x-lg" aria-hidden="true"></i>' +
                '</button>' +
            '</div>' +
            '<div class="nx-toast__progress" aria-hidden="true"></div>';

        var container = getContainer();
        container.appendChild(toast);

        /* Wire close button */
        var closeBtn = toast.querySelector('.nx-toast__close');
        closeBtn.addEventListener('click', function () { dismissToast(toast); });

        /* Enter animation — wait one frame for the transition to fire */
        requestAnimationFrame(function () {
            requestAnimationFrame(function () {
                toast.classList.add('nx-toast--visible');
            });
        });

        /* Progress bar — starts at scaleX(1), shrinks to 0 over duration */
        var progressBar = toast.querySelector('.nx-toast__progress');
        if (progressBar) {
            progressBar.style.transition = 'transform ' + duration + 'ms linear';
            /* Push the shrink into the next frame so it animates */
            requestAnimationFrame(function () {
                requestAnimationFrame(function () {
                    progressBar.style.transform = 'scaleX(0)';
                });
            });
        }

        /* Auto-dismiss timer */
        var timer = setTimeout(function () { dismissToast(toast); }, duration);

        /* Pause timer on hover/focus */
        toast.addEventListener('mouseenter', function () {
            clearTimeout(timer);
            if (progressBar) {
                var computed = window.getComputedStyle(progressBar);
                var currentX = new DOMMatrix(computed.transform).m11; /* scaleX value */
                progressBar.style.transition = 'none';
                progressBar.style.transform = 'scaleX(' + currentX + ')';
            }
        });

        toast.addEventListener('mouseleave', function () {
            if (progressBar) {
                var computed = window.getComputedStyle(progressBar);
                var currentX = new DOMMatrix(computed.transform).m11;
                if (currentX > 0) {
                    var remaining = Math.round(currentX * duration);
                    progressBar.style.transition = 'transform ' + remaining + 'ms linear';
                    progressBar.style.transform = 'scaleX(0)';
                    timer = setTimeout(function () { dismissToast(toast); }, remaining);
                }
            }
        });
    };

    function dismissToast(toast) {
        if (toast.dataset.dismissed) return;
        toast.dataset.dismissed = 'true';
        toast.classList.remove('nx-toast--visible');
        toast.classList.add('nx-toast--hiding');
        /* Remove from DOM after animation completes */
        setTimeout(function () {
            if (toast.parentNode) toast.parentNode.removeChild(toast);
        }, 350);
    }

    function escapeHtml(str) {
        return String(str)
            .replace(/&/g, '&amp;')
            .replace(/</g, '&lt;')
            .replace(/>/g, '&gt;')
            .replace(/"/g, '&quot;')
            .replace(/'/g, '&#39;');
    }

    /* -------------------------------------------------------
       Boot: read server-injected TempData from hidden element
       ------------------------------------------------------- */
    document.addEventListener('DOMContentLoaded', function () {

        /* Read & fire any server-side TempData notifications */
        var dataEl = document.getElementById('nx-toast-data');
        if (dataEl) {
            try {
                var messages = JSON.parse(dataEl.textContent || dataEl.innerText || '[]');
                messages.forEach(function (m) {
                    /* Small stagger so multiple toasts feel intentional */
                    setTimeout(function () {
                        window.NxToast(m.type, m.text, m.actionUrl, m.actionText);
                    }, (m.index || 0) * 180);
                });
            } catch (e) {
                /* Silent fail — do nothing */
            }
        }

        /* -------------------------------------------------------
           AJAX Add-To-Cart Form Interceptor
           ------------------------------------------------------- */
        document.addEventListener('submit', function (e) {
            var form = e.target;
            if (form && form.matches('.add-to-cart-form')) {
                e.preventDefault();
                var submitBtn = form.querySelector('button[type="submit"]');
                var originalHtml = submitBtn ? submitBtn.innerHTML : '';
                if (submitBtn) {
                    submitBtn.disabled = true;
                    submitBtn.innerHTML = '<span class="spinner-border spinner-border-sm" role="status" aria-hidden="true"></span> Adding...';
                }

                var formData = new FormData(form);

                fetch(form.action || '/Cart/Add', {
                    method: 'POST',
                    body: formData,
                    headers: {
                        'X-Requested-With': 'XMLHttpRequest'
                    }
                })
                .then(function (res) {
                    if (!res.ok && res.status === 401) {
                        window.location.href = '/Account/Login';
                        return;
                    }
                    return res.json();
                })
                .then(function (data) {
                    if (data) {
                        if (data.redirectUrl) {
                            window.location.href = data.redirectUrl;
                            return;
                        }
                        if (data.success) {
                            window.NxToast('success', data.message, data.actionUrl || '/Cart', data.actionText || 'View Cart');
                            if (typeof data.cartCount !== 'undefined') {
                                updateNavbarCartCount(data.cartCount);
                            }
                        } else {
                            window.NxToast('error', data.message);
                        }
                    }
                })
                .catch(function () {
                    /* Fallback to standard form submission */
                    form.submit();
                })
                .finally(function () {
                    if (submitBtn) {
                        submitBtn.disabled = false;
                        submitBtn.innerHTML = originalHtml;
                    }
                });
            }
        });

        function updateNavbarCartCount(count) {
            var badge = document.getElementById('navbarCartBadge');
            if (badge) {
                badge.textContent = count;
                if (count > 0) {
                    badge.classList.remove('d-none');
                } else {
                    badge.classList.add('d-none');
                }
            }
        }

        /* -------------------------------------------------------
           Broken Image Fallback Handler
           ------------------------------------------------------- */
        var images = document.querySelectorAll('img');
        images.forEach(function (img) {
            img.addEventListener('error', function () {
                if (!this.dataset.hasFailed) {
                    this.dataset.hasFailed = 'true';
                    this.style.display = 'none';
                    if (this.parentElement) {
                        var placeholder = document.createElement('div');
                        placeholder.className =
                            'rounded-3 bg-light d-flex align-items-center justify-content-center text-secondary border w-100 h-100';
                        placeholder.style.minHeight = '60px';
                        placeholder.innerHTML = '<i class="bi bi-box-seam fs-3 text-muted"></i>';
                        this.parentElement.appendChild(placeholder);
                    }
                }
            });
        });

        /* -------------------------------------------------------
           Live Image URL Preview for Product / Category Forms
           ------------------------------------------------------- */
        /* -------------------------------------------------------
     Live Image URL Preview for Product / Category Forms
     Supports HTTP URLs and Base64 images (JPG, PNG, WebP)
     ------------------------------------------------------- */

        (function () {
            var imageUrlInputs = document.querySelectorAll(
                'input[name="ImageUrl"], input#ImageUrl'
            );

            imageUrlInputs.forEach(function (input) {

                var previewImg = document.getElementById('imagePreviewImg');
                var previewPlaceholder = document.getElementById('imagePreviewPlaceholder');

                if (!previewImg) return;

                function updatePreview() {
                    var url = input.value.trim();

                    if (!url) {
                        previewImg.removeAttribute('src');
                        previewImg.classList.add('d-none');

                        if (previewPlaceholder) {
                            previewPlaceholder.classList.remove('d-none');
                        }

                        return;
                    }

                    previewImg.onload = function () {
                        previewImg.classList.remove('d-none');

                        if (previewPlaceholder) {
                            previewPlaceholder.classList.add('d-none');
                        }
                    };

                    previewImg.onerror = function () {
                        previewImg.classList.add('d-none');

                        if (previewPlaceholder) {
                            previewPlaceholder.classList.remove('d-none');
                        }
                    };

                    previewImg.src = url;
                }

                input.addEventListener('input', updatePreview);
                input.addEventListener('change', updatePreview);

                updatePreview();
            });
        })();

        /* -------------------------------------------------------
           Universal NexusMarket Confirmation Modal Engine
           ------------------------------------------------------- */
        var nxTargetForm = null;
        var nxIsSubmitting = false;

        var nxConfirmModalEl = document.getElementById('nxConfirmModal');
        if (nxConfirmModalEl) {
            nxConfirmModalEl.addEventListener('show.bs.modal', function (event) {
                nxIsSubmitting = false;
                var button = event.relatedTarget;
                if (!button) return;

                // Check optional pre-validation (e.g. required form inputs before modal opens)
                var form = button.getAttribute('data-form-id') ?
                    document.getElementById(button.getAttribute('data-form-id')) :
                    button.closest('form');

                var statusSelectSelector = button.getAttribute('data-confirm-status-select');
                var statusFrom = button.getAttribute('data-confirm-status-from');
                if (statusSelectSelector && form) {
                    var selectEl = document.querySelector(statusSelectSelector);
                    if (selectEl && selectEl.value === 'Cancelled') {
                        var reasonInput = form.querySelector('input[name="CancellationReason"]');
                        if (!reasonInput || !reasonInput.value.trim()) {
                            event.preventDefault();
                            if (reasonInput) reasonInput.focus();
                            if (window.NxToast) {
                                window.NxToast('warning', 'Please provide a cancellation reason before cancelling the order.');
                            }
                            return;
                        }
                    }
                }

                // 1. Dynamic values
                var title = button.getAttribute('data-confirm-title') || 'Confirm Action';
                var message = button.getAttribute('data-confirm-message') || 'Are you sure you want to proceed?';
                var target = button.getAttribute('data-confirm-target') || '';
                var note = button.getAttribute('data-confirm-note') || '';
                var type = button.getAttribute('data-confirm-type') || 'danger';
                var btnText = button.getAttribute('data-confirm-btn-text') || 'Confirm';
                var btnLoading = button.getAttribute('data-confirm-btn-loading') || 'Processing...';
                var customBtnClass = button.getAttribute('data-confirm-btn-class') || '';
                var customIcon = button.getAttribute('data-confirm-icon') || '';
                var formId = button.getAttribute('data-form-id');

                // Dynamic resolution for Order Status Dropdown
                if (statusSelectSelector) {
                    var selectEl = document.querySelector(statusSelectSelector);
                    if (selectEl) {
                        var selectedStatus = selectEl.value;
                        if (selectedStatus === 'Cancelled') {
                            title = 'Cancel Order?';
                            message = 'You are about to cancel this order. This action will cancel remaining fulfillment.';
                            type = 'danger';
                            btnText = 'Cancel Order';
                            btnLoading = 'Cancelling...';
                            customIcon = 'bi-x-circle-fill';
                        } else {
                            title = 'Update Order Status?';
                            message = 'You are about to change this order from ' + (statusFrom || 'current status') + ' to ' + selectedStatus + '.';
                            type = 'primary';
                            btnText = 'Update Status';
                            btnLoading = 'Updating...';
                            customIcon = 'bi-arrow-repeat';
                        }
                    }
                }

                // 2. Resolve target form
                nxTargetForm = formId ? document.getElementById(formId) : button.closest('form');

                // 3. Populate title, target, message, note safely via textContent
                var titleEl = nxConfirmModalEl.querySelector('#nxConfirmModalTitle');
                if (titleEl) titleEl.textContent = title;

                var msgEl = nxConfirmModalEl.querySelector('#nxConfirmMessage');
                if (msgEl) msgEl.textContent = message;

                var targetWrapper = nxConfirmModalEl.querySelector('#nxConfirmTargetWrapper');
                var targetNameEl = nxConfirmModalEl.querySelector('#nxConfirmTargetName');
                if (targetWrapper && targetNameEl) {
                    if (target) {
                        targetNameEl.textContent = target;
                        targetNameEl.setAttribute('title', target);
                        targetWrapper.classList.remove('d-none');
                    } else {
                        targetWrapper.classList.add('d-none');
                    }
                }

                var noteEl = nxConfirmModalEl.querySelector('#nxConfirmNote');
                if (noteEl) {
                    if (note) {
                        noteEl.textContent = note;
                        noteEl.classList.remove('d-none');
                    } else {
                        noteEl.classList.add('d-none');
                    }
                }

                // 4. Configure Icon & Bubble
                var iconBubble = nxConfirmModalEl.querySelector('#nxConfirmIconBubble');
                var iconEl = nxConfirmModalEl.querySelector('#nxConfirmIcon');
                if (iconBubble && iconEl) {
                    iconBubble.className = 'stat-card-icon-bubble mx-auto mb-3';
                    iconBubble.style.width = '60px';
                    iconBubble.style.height = '60px';
                    iconBubble.style.fontSize = '1.75rem';
                    iconBubble.style.borderRadius = '50%';

                    if (type === 'danger') {
                        iconBubble.classList.add('bg-danger', 'bg-opacity-10', 'text-danger');
                        iconEl.className = 'bi ' + (customIcon || 'bi-exclamation-triangle-fill');
                    } else if (type === 'warning') {
                        iconBubble.classList.add('bg-warning', 'bg-opacity-10', 'text-warning');
                        iconEl.className = 'bi ' + (customIcon || 'bi-exclamation-circle-fill');
                    } else if (type === 'success') {
                        iconBubble.classList.add('bg-success', 'bg-opacity-10', 'text-success');
                        iconEl.className = 'bi ' + (customIcon || 'bi-check-circle-fill');
                    } else {
                        iconBubble.classList.add('bg-primary', 'bg-opacity-10', 'text-primary');
                        iconEl.className = 'bi ' + (customIcon || 'bi-info-circle-fill');
                    }
                }

                // 5. Configure Submit Button & Cancel Button
                var submitBtn = nxConfirmModalEl.querySelector('#nxConfirmSubmitBtn');
                var cancelBtn = nxConfirmModalEl.querySelector('#nxConfirmCancelBtn');
                var submitIcon = nxConfirmModalEl.querySelector('#nxConfirmSubmitIcon');
                var submitText = nxConfirmModalEl.querySelector('#nxConfirmSubmitText');
                var submitSpinner = nxConfirmModalEl.querySelector('#nxConfirmSubmitSpinner');

                if (submitBtn) {
                    submitBtn.disabled = false;
                    submitBtn.dataset.loadingText = btnLoading;

                    // Apply styling classes
                    submitBtn.className = 'btn flex-grow-1 ' + (customBtnClass || (
                        type === 'danger' ? 'btn-modern-danger' :
                        type === 'success' ? 'btn-modern-success' :
                        type === 'warning' ? 'btn-modern-warning' :
                        'btn-modern-primary'
                    ));

                    if (submitIcon) {
                        submitIcon.classList.remove('d-none');
                        if (type === 'danger') {
                            submitIcon.innerHTML = '<i class="bi bi-trash3"></i>';
                        } else if (type === 'success') {
                            submitIcon.innerHTML = '<i class="bi bi-check-lg"></i>';
                        } else {
                            submitIcon.innerHTML = '<i class="bi bi-check2"></i>';
                        }
                    }
                    if (submitText) submitText.textContent = btnText;
                    if (submitSpinner) submitSpinner.classList.add('d-none');
                }

                if (cancelBtn) cancelBtn.disabled = false;
            });

            // 6. Submit Button Handler with Duplicate Submission Prevention
            var nxSubmitBtn = nxConfirmModalEl.querySelector('#nxConfirmSubmitBtn');
            if (nxSubmitBtn) {
                nxSubmitBtn.addEventListener('click', function () {
                    if (nxIsSubmitting || !nxTargetForm) return;
                    nxIsSubmitting = true;

                    nxSubmitBtn.disabled = true;

                    var cancelBtn = nxConfirmModalEl.querySelector('#nxConfirmCancelBtn');
                    if (cancelBtn) cancelBtn.disabled = true;

                    var submitIcon = nxConfirmModalEl.querySelector('#nxConfirmSubmitIcon');
                    if (submitIcon) submitIcon.classList.add('d-none');

                    var submitSpinner = nxConfirmModalEl.querySelector('#nxConfirmSubmitSpinner');
                    if (submitSpinner) submitSpinner.classList.remove('d-none');

                    var submitText = nxConfirmModalEl.querySelector('#nxConfirmSubmitText');
                    if (submitText) {
                        submitText.textContent = nxSubmitBtn.dataset.loadingText || 'Processing...';
                    }

                    nxTargetForm.submit();
                });
            }
        }

        /* -------------------------------------------------------
           Form Submit Double-Click Prevention (non-AJAX forms)
           ------------------------------------------------------- */
        var postForms = document.querySelectorAll('form[method="post"]:not(.add-to-cart-form)');
        postForms.forEach(function (form) {
            form.addEventListener('submit', function () {
                var submitBtn = form.querySelector('button[type="submit"]:not(.btn-link)');
                if (submitBtn && !form.dataset.submitting) {
                    form.dataset.submitting = 'true';
                    setTimeout(function () {
                        submitBtn.classList.add('disabled');
                    }, 10);
                }
            });
        });
    });

}());
