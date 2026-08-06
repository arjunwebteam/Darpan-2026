    (function (w, d, s, l, i) {
        w[l] = w[l] || [];
        w[l].push({
            'gtm.start': new Date().getTime(),
            event: 'gtm.js'
        });
        var f = d.getElementsByTagName(s)[0],
            j = d.createElement(s),
            dl = l != 'dataLayer' ? '&l=' + l : '';
        j.async = true;
        j.src = 'https://www.googletagmanager.com/gtm.js?id=' + i + dl;
        f.parentNode.insertBefore(j, f);
    })(window, document, 'script', 'dataLayer', 'GTM-5BFRK7N');


    document.onscroll = function () {
        if (window.innerHeight + window.scrollY > document.body.clientHeight) {
            document.getElementById('know-requirements-icon').style.display = 'none';
        }
    };

    function myFunction() {
        var month = [
            "January", "February", "March", "April",
            "May", "June", "July", "August",
            "September", "October", "November", "December"
        ];

        var d = new Date();
        var n = month[d.getMonth()];
        $('#VisitingMonth').val(n);
    }


    //// VWO
    //window._vwo_code || (function () {
    //    var account_id = 918952,
    //        version = 2.1,
    //        settings_tolerance = 2000,
    //        hide_element = 'body',
    //        hide_element_style = 'opacity:0 !important;filter:alpha(opacity=0) !important;background:none !important',
    //        f = false,
    //        w = window,
    //        d = document,
    //        cK = '_vwo_' + account_id + '_settings',
    //        cc = {};

    //    try {
    //        var c = JSON.parse(localStorage.getItem('_vwo_' + account_id + '_config'));
    //        cc = c && typeof c === 'object' ? c : {};
    //    } catch (e) { }

    //    var stT = cc.stT === 'session' ? w.sessionStorage : w.localStorage;

    //    var code = {
    //        settings_tolerance: function () {
    //            return cc.sT || settings_tolerance;
    //        },
    //        finish: function () {
    //            if (!f) {
    //                f = true;
    //                var t = d.getElementById('_vis_opt_path_hides');
    //                if (t) t.parentNode.removeChild(t);
    //            }
    //        },
    //        addScript: function (e) {
    //            var t = d.createElement('script');
    //            t.type = 'text/javascript';
    //            if (e.src) {
    //                t.src = e.src;
    //            } else {
    //                t.text = e.text;
    //            }
    //            d.getElementsByTagName('head')[0].appendChild(t);
    //        },
    //        load: function (e) {
    //            var o = new XMLHttpRequest();
    //            o.open('GET', e, true);
    //            o.responseType = 'text';
    //            o.onload = function () {
    //                if (o.status === 200) {
    //                    code.addScript({ text: o.responseText });
    //                } else {
    //                    code.finish();
    //                }
    //            };
    //            o.onerror = function () {
    //                code.finish();
    //            };
    //            o.send();
    //        },
    //        init: function () {
    //            var e = this.settings_tolerance();
    //            window._vwo_settings_timer = setTimeout(function () {
    //                code.finish();
    //            }, e);

    //            var o = 'https://dev.visualwebsiteoptimizer.com/j.php?a=' + account_id + '&u=' + encodeURIComponent(d.URL) + '&vn=' + version;
    //            this.load(o + '&x=true');
    //        }
    //    };

    //    w._vwo_code = code;
    //    code.init();
    //})();


    // LiveChat
    //var __lc = {};
    //__lc.license = 6155101;

    //(function () {
    //    var lc = document.createElement('script');
    //    lc.type = 'text/javascript';
    //    lc.async = true;
    //    lc.src = (document.location.protocol == 'https:' ? 'https://' : 'http://') + 'cdn.livechatinc.com/tracking.js';
    //    var s = document.getElementsByTagName('script')[0];
    //    s.parentNode.insertBefore(lc, s);
    //})();


    ////// Nivo Slider
    //$(window).on('load', function () {
    //    $('#slider').nivoSlider();
    //});





    function CreloadCaptchadonor() {
        document.getElementById('Donationcaptcha').src =
            document.getElementById('Donationcaptcha').src + '/';
    }


    $(function () {
        myFunction();
    });


    window.onRecaptchaSuccess = function (token) {
        document.getElementById('recaptchaResponse').value = token;
        document.getElementById('spandonorsCaptcha').innerHTML = '';
    };


    $(function () {
        myFunction();
        window.location.href = "@baseurl@DarpanApp.BLL.Common.EncodeURL(ViewBag.Name)/@ViewBag.id/beddingsolution/acknowledgement.html?from=@(ViewBag.From != null && ViewBag.From != "" ? DarpanApp.BLL.Common.EncodeURL(ViewBag.From) : "")#contact";
        $(document).pjScrollUp({
            imgSrc: "img/toparrow.png"
        });
    });

    dataLayer.push({
        'event': 'enhanced_lead',
        'enhanced_conversion_data': {
            "email": '@ViewBag.email'
        }
    })

    !function (f, b, e, v, n, t, s) {
        if (f.fbq) return; n = f.fbq = function () {
            n.callMethod ?
                n.callMethod.apply(n, arguments) : n.queue.push(arguments)
        };
        if (!f._fbq) f._fbq = n; n.push = n; n.loaded = !0; n.version = '2.0';
        n.queue = []; t = b.createElement(e); t.async = !0;
        t.src = v; s = b.getElementsByTagName(e)[0];
        s.parentNode.insertBefore(t, s)
    }(window, document, 'script',
        'https://connect.facebook.net/en_US/fbevents.js');
    fbq('init', '553995102576496');
    fbq('track', 'PageView');

    var LC_API = LC_API || {};
    LC_API.on_chat_started = function () {
        // track this chat in Google AdWords
        var google_conversion_id, google_conversion_label, img;

        google_conversion_id = '949554986';
        google_conversion_label = '48SbCLKa_18Qqp7kxAM';
        img = new Image(1, 1);
        img.src = 'http://www.googleadservices.com/pagead/conversion/' + google_conversion_id + '/?label=' + google_conversion_label + '&script=0';
    };