<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="EditorPage.aspx.cs" Inherits="Sitecore.Shell.Controls.RichTextEditor.EditorPage" %>

<%@ Register Assembly="Sitecore.Kernel" Namespace="Sitecore.Web.UI.HtmlControls" TagPrefix="sc" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<!DOCTYPE html>
<html style="overflow: hidden; width: 100%; height: 100%">
<head runat="server">
    <title>Sitecore</title>
    <link href="/sitecore/shell/Themes/Standard/Default/Content Manager.css" rel="stylesheet" type="text/css" />
    <link href="/sitecore/shell/Themes/Standard/Default/Dialogs.css" rel="stylesheet" type="text/css" />
    <style type="text/css">
        <asp:Placeholder ID="EditorStyles" runat="server" />

        textarea {
            outline: none;
        }
    </style>

    <script src="/sitecore/shell/controls/lib/jquery/jquery-1.12.4.min.js" type="text/javascript"></script>
    <script type="text/javascript">
        if (typeof(window.$sc) == "undefined") window.$sc = jQuery.noConflict();
    </script>
    <script src="/sitecore/shell/controls/lib/prototype/prototype.js" type="text/javascript"></script>
    <script type="text/javascript" src="/sitecore/shell/Controls/Rich Text Editor/EditorPage.js"></script>

    <script type="text/javascript">
        <asp:Placeholder runat="server" ID="ScriptConstants" />

        var scRichText = new Sitecore.Controls.RichEditor(scClientID);
        var currentKey = null;

        var $j = jQuery.noConflict();
        var cEditor; //variable to store editor reference

        $j(document).ready(function() {
            $j(".reMode_design").click(function() {
                RemoveInlineScripts();
            });
            $j(window).resize(function() {
                if(cEditor)
                {
                    //upon window resize: reset current mode, forces editor to perform resize
                    cEditor.set_mode(cEditor.get_mode());
                }
            });
        });

        function RemoveInlineScripts() {
            if (scRemoveScripts === "true") {
               removeInlineScriptsInRTE(scRichText);
            }
        }

        function scLoad(key, html) {
            if (key == currentKey) {
                scRichText.setText(html);
                scRichText.setFocus();
                return;
            }
            currentKey = key;
        }

        function OnClientLoad(editor) {
            cEditor = editor; //store editor reference to be used in resize handler
            editor.attachEventHandler("mouseup", function() {
                var element = editor.getSelection().getParentElement();
                if (element !== undefined && element.tagName != undefined && element.tagName.toUpperCase() === "IMG") {
                    fixImageParameters(element, prefixes.split("|"));
                }
            });

            scRichText.onClientLoad(editor);

            var filter = new WebControlFilter();
            editor.get_filtersManager().add(filter);

            var protoFilter = new PrototypeAwayFilter();
            editor.get_filtersManager().add(protoFilter);

            var imageFilter = new ImageSourceFilter();
            editor.get_filtersManager().add(imageFilter);

            setTimeout(function() {
                var filterManager = editor.get_filtersManager();
                var myFilter = filterManager.getFilterByName("Sitecore WebControl filter");
                var myImageFilter = filterManager.getFilterByName("Sitecore ImageSourceFilter filter");

                myFilter.getDesignContent(editor.get_contentArea());
                myImageFilter.getDesignContent(editor.get_contentArea());

                editor.fire("ToggleTableBorder");
                editor.fire("ToggleTableBorder");

                editor.setFocus();
            }, 0);
        }

        function scSendRequest(evt, command) {
            if (command == "editorpage:accept") {
                removeExtraSpaceOnAccept();
            }

            RemoveInlineScripts();

            var editor = scRichText.getEditor();
            if (editor.get_mode() == 2) { // If in HTML edit mode
                editor.set_mode(1); // Set mode to Design
            }

            $("EditorValue").value = editor.get_html(true);

            RemoveInlineScripts();
            scForm.browser.clearEvent(evt);

            scForm.postRequest("", "", "", command);

            return false;
        }

        function removeExtraSpaceOnAccept() {
            var editor = scRichText.getEditor();
            if (editor.get_html(true) == "&nbsp;") {
                editor.set_html("");
            }
        }

        function OnClientInit(editor) {

            // Called from - /sitecore/shell/Controls/Rich Text Editor/Dialogs/LinkManager.ascx
            window.addEventListener('message', function (event) {
                const relExp = new RegExp('rel=[\'\"](.*?)[\'\"]');
                if (event.data = "RemoveLinkRel") {
                    let linkHtml = editor.getSelectionHtml();
                    newHtml = linkHtml.replace(relExp, '');
                    editor.pasteHtml(newHtml);
                }
            });

        }

        function OnClientModeChange(editor, args) {}

    </script>
</head>

<body class="scStretch">

    <form runat="server" id="mainForm" class="scStretch">

        <sc:AjaxScriptManager runat="server" />
        <sc:ContinuationManager runat="server" />
        <telerik:RadScriptManager ID="ScriptManager1" runat="server" />

        <input type="hidden" id="EditorValue" />

        <div class="scStretch scFlexColumnContainer">

            <div class="scFlexContent">
                <div class="scStretchAbsolute scDialogContentContainer">

                    <asp:UpdatePanel ID="EditorUpdatePanel" class="scStretch" runat="server">
                    <ContentTemplate>
                        <telerik:RadFormDecorator ID="formDecorator" runat="server" DecoratedControls="All" />
                        <telerik:radeditor
                            id="Editor"
                            runat="server"
                            cssclass="scRadEditor"
                            width="100%"
                            contentfilters="DefaultFilters"
                            dialogscssfile="/sitecore/shell/themes/standard/default/Content Manager.css"
                            stripformattingoptions="MSWordRemoveAll,ConvertWordLists"
                            stripformattingonpaste="MSWordRemoveAll,ConvertWordLists"
                            localizationpath="~/sitecore/shell/Controls/Rich Text Editor/Localization/"
                            skin="Metro"
                            toolsfile="~/sitecore/shell/Controls/Rich Text Editor/ToolsFile.xml"
                            imagemanager-uploadpaths="/media library"
                            imagemanager-deletepaths="/media library"
                            imagemanager-viewpaths="/media library"
                            flashmanager-uploadpaths="/media library"
                            flashmanager-deletepaths="/media library"
                            flashmanager-viewpaths="/media library"
                            mediamanager-uploadpaths="/media library"
                            mediamanager-deletepaths="/media library"
                            mediamanager-viewpaths="/media library"
                            documentmanager-viewpaths="/media library"
                            templatemanager-uploadpaths="/media library"
                            templatemanager-deletepaths="/media library"
                            templatemanager-viewpaths="/media library"
                            thumbsuffix="thumb"
                            onclientcommandexecuted="OnClientCommandExecuted"
                            onclientload="OnClientLoad"
                            onclientselectionchange="OnClientSelectionChange"
                            onclientinit="OnClientInit"
                            onclientmodechange="OnClientModeChange"
                            onclientpastehtml="OnClientPasteHtml"
                            externaldialogspath="~/sitecore/shell/Controls/Rich Text Editor/Dialogs/" />

                    </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
            </div>

            <script type="text/javascript" src="/sitecore/shell/Controls/Rich Text Editor/RichText Commands.js"></script>
            <script type="text/javascript" src="/sitecore/shell/Controls/Rich Text Editor/RTEfixes.js"></script>

            <asp:PlaceHolder ID="EditorClientScripts" runat="server" />

            <div id="scButtons" class="scFormDialogFooter">
                <div class="footerOkCancel">
                    <sc:Button Class="scButton scButtonPrimary" Click="javascript: if (Prototype.Browser.IE) { var designModeBtn = $$(\'.reMode_design\')[0]; designModeBtn && designModeBtn.click(); } scSendRequest(event, \'editorpage:accept\');" ID="OkButton" KeyCode="13" runat="server">
                        <sc:Literal runat="server" Text="Accept" />
                    </sc:Button>
                    <sc:Button Click="javascript:scSendRequest(event, \'editorpage:reject\')" ID="CancelButton" KeyCode="27" runat="server">
                        <sc:Literal runat="server" Text="Reject" />
                    </sc:Button>
                </div>
            </div>

        </div>

        <script type="text/javascript">
            fixFirefoxPaste();
        </script>

    </form>

</body>
</html>